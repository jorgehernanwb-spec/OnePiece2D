# LUFFY-004A.1 — Correcciones avanzadas de combate y sombrero

## 1. Auditoría

Se revisaron el Animator asignado a Luffy, la entrada J/K, los tiempos de combo, las cajas de impacto y la separación entre `LuffyMotor`, `LuffyGroundCheck` y `LuffyAnimation`. Los 30 PNG nuevos tienen lienzos transparentes de 320 × 384. CombatIdle, CombatWalk y HatPutOn tienen 30 filas bajo la base visible. Los golpes agachados tienen entre 30 y 33. AirKickExtended varía entre 52 y 139 y muestra la extensión más baja en el cuarto fotograma.

Los importadores nuevos usan **Single, 192 PPU, Bilinear y sin compresión**. Los sprites terrestres se anclan a la línea visible de los pies. AirKickExtended usa un pivote común para conservar la extensión dibujada. Se conservaron los PNG y los recursos de movimiento aprobados.

## 2. Arquitectura y archivos

- `Assets/_Game/Scripts/Combat/LuffyCombat.cs` y `AttackDefinition.cs` integran las dos variantes agachadas y los parámetros de la patada aérea extendida. Las definiciones de golpes normales y las reglas de combos de pie se conservan.
- `Assets/_Game/Scripts/Player/LuffyMotor.cs` mantiene el collider de agachado durante un ataque bajo, incluso al soltar S o ↓. Conserva el mismo bloqueo de caminar y saltar mientras el collider está agachado.
- `Assets/_Game/Scripts/Player/LuffyHat.cs` controla exploración, combate, espera y colocación. `LuffyAnimation.cs` coordina los cambios con el Animator. `HatSpritePresentation.cs` compone las capas visuales y mantiene una pose con sombrero atrás cuando los clips básicos de aire o agachado muestran el sombrero en la cabeza.
- El controlador existente añade los estados CrouchPunch, CrouchKick, CombatIdle, CombatWalk y HatPutOn. El clip de ataque AirKick reutiliza el estado y GUID anteriores. Los cinco clips nuevos están en `Assets/_Game/Animations/Luffy`.
- `PrototypeMovement.unity` enlaza componentes y sprites al Luffy existente. Se añaden los `.meta` de recursos nuevos y se preservan los GUID existentes. Se actualizaron las suites mediante `NormalCombatTests.cs`, `LuffyHatTests.cs` y `LuffyMovementTests.cs`.

## 3. Animaciones y parámetros

| Componente | Comportamiento inicial |
| --- | --- |
| Golpe agachado | **S o ↓ + J** reproduce CrouchPunch en 0,20 s. **S o ↓ + K** reproduce CrouchKick en 0,30 s. Usan cajas bajas y se ejecutan por separado de la cadena de pie. |
| AirKickExtended | **K** en el aire reproduce cinco fotogramas en 0,30 s, una vez por periodo en el aire. La caja se activa en el cuarto fotograma, al 60–80 % del ataque, con centro local (0,33; −1,08), tamaño (0,44; 0,36) y reflejo al mirar a la izquierda. |
| LuffyHat | **Post Attack Delay = 2,5 s**, medido desde que termina el ataque más reciente. **Put On Duration = 0,5 s**. |
| HatPutOn | Aparece tras la espera si Luffy tiene apoyo y una pose compatible. Caminar usa la parte superior de HatPutOn y las piernas de CombatWalk, avanzadas por distancia recorrida. Si la postura se vuelve incompatible, la colocación se reinicia cuando vuelve a ser válida. |

Cada ataque cambia directamente a una pose con sombrero atrás. Un nuevo ataque cancela HatPutOn y reinicia la espera. Tras colocar el sombrero, Luffy vuelve a Idle o Walk de exploración. La posición del Rigidbody2D sigue bajo control del motor. La reaparición restablece el estado de exploración.

## 4. Puntos de revisión visual

- HatPutOn contiene poses de cuerpo entero con piernas plantadas. La variante caminando recorta en la cintura y reutiliza la marcha de combate. La unión torso-piernas depende de la silueta de cada fotograma, especialmente cuando sube la rodilla.
- En aire, agachado y recepción de impacto, el modo combate reutiliza poses con el sombrero atrás mientras espera una postura apta para HatPutOn. Son poses de prototipo. Los clips básicos aprobados se conservan.
- AirKickExtended tiene el pie dirigido abajo y ligeramente adelante. El alcance se ajustó al cuarto fotograma. Falta evaluar interactivamente el encaje y la lectura de las poses en ambos sentidos.

## 5. Validación manual

1. En `PrototypeMovement`, acércate al objetivo y mantén **S** o **↓** con **J** y luego con **K**. Suelta la tecla de agachado durante cada golpe y comprueba que Luffy siga bajo hasta la recuperación.
2. Salta y pulsa **K** con el objetivo bajo el pie. Repite con el objetivo más adelante y fuera de la extensión. Verifica que no haya un segundo uso en el mismo salto.
3. Ataca desde Idle. Comprueba que el sombrero aparezca atrás desde el primer cuadro del golpe. Espera quieto y observa CombatIdle y HatPutOn. Repite caminando y observa CombatWalk, la colocación por capas y el retorno a Walk.
4. Ataca antes de que termine la espera y durante HatPutOn. Comprueba que se vuelva directamente al ataque con sombrero atrás. Repite de modo que la espera caduque mientras estás en el aire o agachado para comprobar el aplazamiento.

## 6. Resultados

- Unity 6000.6.7f1 ejecutó las suites completas con la escena y los recursos entregados. **47/47 EditMode y 26/26 PlayMode**, sin errores C#.
- EditMode verificó los estados del sombrero, la espera, el aplazamiento, la interrupción y la configuración de los clips. PlayMode verificó ambas entradas y colliders agachados, el fotograma aéreo, la ausencia de impacto sobre un objetivo demasiado adelante, el rearme al aterrizar, el cambio directo al ataque y la espera y colocación del sombrero en reposo y en movimiento. Pasaron las regresiones de LUFFY-001 a LUFFY-004A.
- El primer PlayMode detectó una prueba demasiado estricta de velocidad posterior al contacto. La ejecución final compara la velocidad real antes y durante HatPutOn, además del desplazamiento.
