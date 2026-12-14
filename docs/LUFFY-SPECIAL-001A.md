# LUFFY-SPECIAL-001A — Diseño técnico y artístico de Gomu Gomu no Pistol

## Estado actual

En `feature/alvida-boss`, sobre `258fa284bdec52466e2470e772f725fd14c883c9`, el ataque ya está implementado y cableado en `PistolCombatPreview`, `GatlingCombatPreview` y `BazookaCombatPreview`. La primera escena muestra un brazo esquemático mediante `PistolPreview`. El Animator activo de esa escena es `Assets/_Game/Art/Characters/Luffy/Idle/Luffy_Idle_01.controller`. Tiene locomoción, poses de combate, sombrero y los ataques básicos `Luffy_Attack_PunchA/B`. Pistol no llama a `AttackStarted` ni tiene estado propio. La presentación normal sigue el sombrero y la locomoción, normalmente Idle o CombatIdle al detenerse. El alcance y el daño pertenecen a `LuffyPistol` y `AttackHitbox`.

## Auditoría del ataque

| Parámetro | Valor y comportamiento |
| --- | --- |
| Activación | `<Keyboard>/l`. El evento de Input System encola una petición. El siguiente `FixedUpdate` valida el lanzamiento, captura el sentido del motor y entra en Preparation. |
| Duración nominal | 0,72 s desde la aceptación. El paso físico configurado es 0,02 s y cada cambio de fase ocurre en un tick físico. El reloj comienza al aceptar, no al pulsar. Una cancelación puede acortar la acción. |
| Ventana activa | 0,28–0,38 s nominales. Solo durante Impact se llama a `SampleArea`. El muestreo es un rectángulo frontal de 0,48 a 3,20 unidades desde el hombro lógico, con 0,60 unidades de altura. El hombro está 0,18 unidades sobre el Rigidbody. Cada receptor se registra una vez por ataque aunque tenga varios colliders. |
| Daño | 22 HP, empuje 0,18 y reacción configurada como `Stagger` con duración 0,25 s. Entrega estándar. |
| Energía y enfriamiento | 20 PE y 2 s desde la aceptación. `LuffySpecialPowers` usa `SpecialPowerState` de la partida, que valida desbloqueo, energía y cooldown. Pistol inicia la secuencia de primer uso y libera Gatling al lanzar con éxito. La financiación de remate existente puede cubrir un faltante cuando corresponde. El gasto no depende de acertar. |
| Orientación | Se fija `LuffyPistol.Facing` al iniciar. El puño lógico y el rectángulo se reflejan con ese valor. La dirección debe conservarse en todas las capas visuales hasta terminar. |
| Exclusión y cancelación | Requiere suelo, motor activo, disponibilidad de combate, ausencia de guardia solicitada y de agachado o petición de agachado, y control del turno de ataque. `LuffyCombat` bloquea otros ataques, vacía el búfer y bloquea el desplazamiento horizontal por input y el salto. Perder el suelo, el permiso o la propiedad cancela la acción. Derrota, respawn y desactivación limpian el estado. |

[LuffyPistol](../Assets/_Game/Scripts/Combat/LuffyPistol.cs) · [LuffySpecialPowers](../Assets/_Game/Scripts/Player/LuffySpecialPowers.cs) · [SpecialPowerState](../Assets/_Game/Scripts/Combat/SpecialPowerState.cs) · [AttackHitbox](../Assets/_Game/Scripts/Combat/AttackHitbox.cs) · [LuffyCombat](../Assets/_Game/Scripts/Combat/LuffyCombat.cs) · [LuffyMotor](../Assets/_Game/Scripts/Player/LuffyMotor.cs)

## Referencias y diseño

CombatIdle aporta cuatro poses de guardia con sombrero a la espalda. CombatWalk aporta ocho referencias de piernas, sandalias y escala. PunchA y PunchB tienen cuatro poses cada uno y sirven para estudiar giro, nudillos, hombro y contrapeso. Los PNG de estas cuatro familias son de 320 × 384, 192 PPU y pivote (160, 30) px desde abajo a la izquierda. Los cuatro Jump y tres Fall sirven de referencia anatómica, pero utilizan otros pivotes. Por ejemplo, Jump_J1 y Fall_F1 usan y=0 e y=1. HatPutOn ofrece cinco cuadros de referencia del sombrero y su correa. Se deben redibujar el hombro del brazo delantero, el codo, el puño y el estiramiento, con cuerpo, cabeza y piernas apoyados. CombatIdle es reutilizable como referencia de pose y como destino al acabar.

| Tiempo nominal | Fase | Propuesta visual |
| --- | --- | --- |
| 0,00–0,18 s | Preparation | Guardia y carga. El puño lógico retrocede de 0,48 a 0,16 unidades del hombro. |
| 0,18–0,28 s | Extension | Arranque breve y extensión rápida hasta 3,20. Mantener continuidad en el hombro y el contrapeso del otro brazo. |
| 0,28–0,38 s | Impact | Puño completo a máxima extensión. Mantener la altura y el contorno legible durante toda la ventana. |
| 0,38–0,52 s | Retraction | Retroceso de 3,20 a 0,48 con dos pasos de lectura, primero el brazo largo y luego el codo recogiéndose. |
| 0,52–0,72 s | Recovery | Soltar tensión y recomponer la guardia. Al terminar, volver a la locomoción válida. |

**Nueve exposiciones de partida**, en 0,00, 0,09, 0,18, 0,23, 0,28, 0,38, 0,45, 0,52 y 0,62 s. Las fronteras del código tienen prioridad sobre esos puntos de arte. La exposición de Impact se sostiene durante 0,10 s. Si se usa una capa dinámica, el puño puede seguir continuamente el alcance existente entre dibujos de cuerpo, sin estirar el personaje ni añadir fotogramas de daño.

## Lienzo y capas

3,20 unidades son 614,4 px a 192 PPU. Un cuerpo de 320 × 384 tiene solo 160 px disponibles a la derecha de su pivote. La opción recomendada es mantener el cuerpo en **320 × 384, 192 PPU, pivote (160, 30)** y usar una capa de brazo anterior, con anclaje dibujado en el hombro y una pequeña solapa bajo la manga. Separar puño y tramo elástico permite mover el puño sin deformar los nudillos. Dimensionar la capa después de dibujar el puño con margen para la silueta. Como alternativa para sprites completos, **832 × 384, 192 PPU y pivote (160, 30)** dejan 672 px hacia delante, unos 58 px más allá del centro lógico del puño. Validar el espacio real del contorno y la posición del SpriteRenderer al invertir la imagen.

La guía usa la altura de combate habitual del hijo `Visual` (−0,90 unidades respecto de la raíz en CombatIdle) para poner en relación el pivote y el hombro lógico. Verificar en Unity la unión de hombro ilustrado, muñeca y centro lógico del puño. El punto dibujado puede solaparse con la manga, pero el ajuste del dibujo debe respetar el alcance y el apoyo del personaje.

## Integración propuesta

1. Añadir una presentación específica que consulte `Phase`, `PhaseProgress`, `Facing` y `Fist` de `LuffyPistol`. Entrar al recibir `PhaseChanged(Preparation)`, que solo llega tras un lanzamiento aceptado. Si se usa el Animator para las poses de cuerpo, usar un estado visual dedicado y controlar su salida con la fase lógica. No tomar el evento de animación como fuente de daño.
2. Mantener el poseo de cuerpo sin root motion y animar únicamente cabeza, brazos y contrapeso. Reflejar el brazo y sus offsets respecto del mismo pivote que el cuerpo. `flipX` no refleja por sí solo las posiciones de hijos. Evitar un doble reflejo.
3. Presentar el sombrero a la espalda con el arte de Pistol. Coordinar la prioridad con `LuffyAnimation`, `LuffyHat` y `HatSpritePresentation`, que pueden cambiar de estado u ocultar el renderer principal. Mantener la política actual del sombrero y decidir explícitamente cómo se representa un lanzamiento desde Exploration. El retorno normal puede ir a CombatIdle cuando corresponde por estado del sombrero. Si el jugador se mueve o la acción se cancela, devolver el control a la locomoción válida y limpiar todas las capas.
4. Verificar mediante las pruebas existentes y una revisión en PistolCombatPreview que el primer cuadro de extensión máxima coincide con Impact, que una pulsación rechazada no activa el arte, que la retracción se oculta al cancelar y que se conserva el alcance tanto a la derecha como a la izquierda. Revisar caída desde borde, defensas y retorno del sombrero. Vigilar el desfase entre Update y FixedUpdate, la ordenación de capas y el recorte de atlas o cámara.

## Prototipo y estado de Git

La lámina utiliza sprites existentes y una guía esquemática de la geometría. Incluye preparación, extensión, impacto, retracción y recuperación en ambas orientaciones. El rectángulo solo aparece durante Impact. No se han creado sprites finales ni se ha integrado arte en Unity.

[Lámina de poses, alcance y Flip X](../Logs/LUFFY-SPECIAL-001A/prototipo-pistol.png) · [Paquete de referencias](../Logs/LUFFY-SPECIAL-001A/LUFFY-SPECIAL-001A-referencias.zip)

No se ejecutaron suites en esta etapa. Las pruebas de recursos y PlayMode de Pistol se localizaron como referencia. El proyecto conserva sus archivos de producción y el stash de Coby `94cc8cd`. El informe queda local.
