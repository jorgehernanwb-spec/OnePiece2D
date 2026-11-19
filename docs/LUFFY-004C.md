# LUFFY-004C — Sistema de defensa

## 1. Auditoría previa

Se revisaron el mapa Player, el motor y sus colliders, el controlador de animación, los tiempos de combo, la consulta de hitboxes y el contrato `DamageReceiver`. Shift estaba asociado a Sprint en el activo de entrada. Se añadió una acción Guard independiente y se conservaron las asignaciones previas.

Los 12 PNG nuevos tienen lienzo transparente de 320 × 384 y dejan 30–31 filas bajo los pies. Se importaron como Sprite Single, 192 PPU, Bilinear y sin compresión, con pivote centrado en X y alineado a la base visible. La guardia alta y la baja usan siluetas distintas. Los sprites GuardBulletImpact incluyen una bala dibujada y usan una pose baja. Los cuatro fotogramas se reutilizan para ambas guardias y el collider conserva su altura física.

## 2. Arquitectura y archivos

| Archivo | Responsabilidad |
| --- | --- |
| `Assets/Settings/InputSystem_Actions.inputactions` | Añade `Player/Guard` con los dos Shift. |
| `Assets/_Game/Scripts/Combat/GuardMeter.cs`, `LuffyDefense.cs` | Resistencia, ruptura, bloqueo frontal, vida y señal de rebote. |
| `Assets/_Game/Scripts/Combat/DamageReceiver.cs`, `TrainingTarget.cs` | Identidad por bando y receptor de impactos. |
| `Assets/_Game/Scripts/Combat/CombatProjectile.cs` | Proyectil con detección continua por barrido, propiedad, alcance, selección de objetivo y consumo al impactar. |
| `Assets/_Game/Scripts/Combat/DefenseTraining.cs`, `TrainingPirate.cs` | Emisor manual, objetivos de prueba y HUD. |
| `Assets/_Game/Scripts/Combat/LuffyCombat.cs` | Impide nuevos ataques mientras se solicita guardia en tierra. |
| `Assets/_Game/Scripts/Player/LuffyAnimation.cs` | Presentación de guardia y rebote, salida hacia el estado correspondiente y coordinación con el sombrero. |
| `Assets/_Game/Animations/Luffy/Luffy_Guard*.anim` y el Animator existente | Estados GuardStand, GuardCrouch y GuardBulletImpact. |
| `Assets/_Game/Scenes/PrototypeMovement.unity` | Vincula la defensa y añade el tirador de prueba. |
| `Assets/_Game/Tests/EditMode/DefenseTests.cs`, `Assets/_Game/Tests/PlayMode/LuffyMovementTests.cs` | Pruebas de resistencia, entrada, daño y proyectiles. |
| `docs/LUFFY-004C.md` | Auditoría, configuración y validación. |

Se incluyeron los metadatos de scripts, clips y sprites nuevos. Se conservaron los GUID existentes, los clips aprobados, el motor, la patada elástica, la cámara, las plataformas, los límites y la reaparición.

## 3. Reglas y parámetros

| Parámetro | Valor inicial |
| --- | --- |
| Resistencia máxima | 100 |
| Coste de puño / espada / bala | 20 / 25 / 30 |
| Daño que pasa por guardia de puño / espada | 15 % / 35 % |
| Recuperación | 20 puntos/s tras 1 s sin mantener Shift |
| Ruptura | 1 s sin bloqueo; soltar Shift permite regenerar |
| Alcance / velocidad de bala de prueba | 14 unidades / 12 unidades/s |
| Rango de búsqueda para el rebote | 10 unidades hacia el frente, con línea de visión |
| Ventana visual de rebote | 0,32 s |

**Shift** mantiene una guardia terrestre. **S o ↓ + Shift** conserva el collider reducido. En guardia de pie se puede caminar y saltar con el motor habitual. Al despegar, la guardia se desactiva mientras Luffy está en el aire. Si se pulsa Shift durante un ataque, la guardia espera su final. Mantener Shift descarta nuevas entradas de ataque en tierra. La guardia frontal protege del lado hacia el que mira Luffy. Los ataques desde atrás mantienen su daño. Una bala frontal con coste cubierto rebota; si falta resistencia, la agota y aplica el daño normal. Un rebote que gasta el último punto se completa antes de quedar vulnerable.

El barrido del proyectil ignora a su propietario y a los aliados. Tras reflejarse cambia a bando Player, reinicia su alcance y selecciona al pirata visible más cercano delante de Luffy. En empate usa el identificador de entidad. El proyectil viaja en línea recta y sigue colisionando con sólidos. Sin objetivo elegible, sale en la dirección que mira Luffy. Impacto y caducidad consumen la bala.

El temporizador del sombrero conserva su valor al defender. La colocación se aplaza mientras dura la guardia. Las poses nuevas traen el sombrero dibujado en la espalda, incluso si la guardia se inició en exploración. Es una limitación de las imágenes y el estado del sombrero de exploración vuelve a verse al soltar Shift.

## 4. Validación manual

1. Abre `PrototypeMovement` y pulsa **Play**. Mantén Shift y luego añade S o ↓. Suelta y prueba J. Pulsa Shift durante J para verificar que la guardia espere la recuperación. En guardia de pie, salta para comprobar que se desactive en el aire.
2. Mira al tirador morado y usa **F6** para simular un puño y **F7** para una espada. Compara vida y resistencia con y sin Shift y mirando de espaldas. Mantén Shift sin ataques y observa que la barra quede estable.
3. Pulsa **F8** sin Shift. La bala debe atravesar al objetivo de entrenamiento pirata y dañar a Luffy. Repite mirando a la derecha con Shift para reflejarla hacia el pirata más próximo.
4. Para probar al tirador, deshabilita temporalmente el `BoxCollider2D` de `Training Target` durante Play y repite F8 con guardia. El tirador morado debe parpadear en rojo. Coloca un collider sólido en el trayecto de salida para comprobar el bloqueo.
5. Pulsa F7 cuatro veces con guardia y mirando al emisor. Con la resistencia agotada, pulsa F8. Comprueba que la bala cause daño. Suelta Shift y espera la recuperación.
6. En la vista Game, revisa el aspecto de GuardBulletImpact. El sprite contiene una bala pintada. El proyectil real continúa activo durante el rebote, pero su render se oculta brevemente para evitar duplicarla.

## 5. Resultados y pendientes

- Unity 6000.6.7f1 ejecutó las suites completas en una copia temporal con los archivos entregados. **58/58 casos EditMode y 37/37 PlayMode**, sin errores de compilación C#.
- Se verificaron guardia alta y baja, collider, bloqueo de ataques, salida al saltar, daño frontal y trasero, coste, recuperación, ruptura y resistencia insuficiente. Las pruebas de proyectiles cubrieron aliados, cambio de propiedad y bando, objetivo más cercano, tirador original, obstáculos e impacto único. La guardia aplazó la colocación del sombrero conservando su temporizador. Pasaron las regresiones de las etapas anteriores.
- Queda pendiente la revisión visual interactiva de la entrada a guardia, el rebote y la diferencia entre las poses de guardia alta y baja. Los emisores son herramientas del prototipo y no incluyen IA.
