# LUFFY-005.2 — Animaciones de muerte y alineación con el suelo

## 1. Auditoría

LUFFY-005.1 reproducía una pose reutilizada de Crouch y rotaba el hijo visual para representar el cuerpo tendido. El punto inferior se recalculaba según la geometría rotada. Se verificaron los clips, la escala unitaria de Luffy, el Rigidbody2D, el collider, el Animator y las secuencias existentes de fundido y cámara.

Los 14 PNG suministrados miden **512 × 384** y tienen fondo transparente. Su base visible queda entre las filas **30 y 32** contando desde abajo. La última caída y la primera pose tendida tienen siluetas próximas: la primera ocupa horizontalmente los píxeles 62–449 y la segunda 60–450. Sus bases varían un píxel. Los sprites tendidos son más anchos por su postura. Se conservó la escala habitual de Luffy.

## 2. Importación y alineación

- Sprite Single, **192 PPU**, Bilinear y sin compresión. El pivote usa el centro horizontal del lienzo y la primera fila visible con alfa ≥ 128 desde abajo. Los cambios de margen vertical quedan compensados por fotograma.
- El origen del hijo `Visual` se ancla a `offset.y − size.y / 2` del collider. Su posición sigue al Rigidbody2D durante la caída. Los últimos cuadros de contacto se reservan hasta recibir apoyo.
- Tras el fundido a negro se reutiliza el punto inicial. La física completa la bajada hasta el suelo con la pantalla cubierta y entonces comienza Respawn. Los controles y los **2 s** de protección arrancan al completar el revelado.
- La pose tendida toma la orientación previa del renderer. El centro horizontal del lienzo y la línea de apoyo se mantienen entre sus dos cuadros. Tras la tercera derrota se congela el Animator sobre el último cuadro tendido.

## 3. Clips y transiciones

| Clip existente | Cuadros nuevos | Uso |
| --- | ---: | --- |
| `Luffy_DeathHit.anim` | 3 | Reacción de 0,18 s con los valores del prototipo. |
| `Luffy_DeathFall.anim` | 5 | Pérdida de equilibrio y contacto. Duración de 0,55 s, ampliable si todavía está en el aire. |
| `Luffy_DeathIdle.anim` | 2 | Pose apoyada durante 1 s y mantenimiento durante el oscurecimiento. |
| `Luffy_Respawn.anim` | 4 | Recuperación apoyada durante el revelado de 0,30 s, solo en las primeras dos derrotas. |

El Animator usa el tiempo normalizado que le entrega la secuencia. Los tiempos del Inspector controlan la duración visible de cada fase. Los clips nuevos de esta revisión son reemplazos de contenido en los cuatro activos ya referenciados. Se conservaron sus GUID y estados. El punto seguro de LUFFY-005.1 sigue siendo el respaldo cuando una derrota en un hueco carece de apoyo físico alcanzable.

## 4. Archivos creados o modificados

- Los cuatro clips de la tabla, en `Assets/_Game/Animations/Luffy`.
- Metadatos de las carpetas y los 14 sprites de `Assets/_Game/Art/Characters/Luffy/Death`. Se conservaron los PNG.
- `Assets/_Game/Scripts/Player/DeathTimeline.cs`, `LuffyDeathPose.cs`, `LuffyGameOverSequence.cs` y `LuffyDefeat.cs`.
- `Assets/_Game/Tests/EditMode/DeathTimelineTests.cs`, `Assets/_Game/Tests/PlayMode/LuffyMovementTests.cs` y este informe.

## 5. Validación manual en Unity

1. Abre `PrototypeMovement` y pulsa Play. Provoca una derrota en la cubierta. Revisa cuadro a cuadro la línea de pies, manos y cuerpo durante DeathHit, DeathFall y DeathIdle. Comprueba la continuidad entre DeathFall 05 y DeathIdle 01.
2. Repite estando en el aire. Los cuadros de contacto deben aparecer cuando Luffy llega al suelo. Mira que la pose tendida mantenga la posición durante la pausa.
3. En las derrotas primera y segunda, confirma que el inicio se revela con Luffy apoyado. Durante Respawn observa manos y pies y la transición hacia Idle. Prueba la protección al devolver el control y comprueba que se conserva el progreso.
4. Pierde la tercera vida cerca de un extremo. Comprueba el acercamiento, la pose tendida a ras de la cubierta y que R funciona únicamente tras GAME OVER.

## 6. Resultados y revisión visual pendiente

- Unity 6000.6.7f1 ejecutó las suites completas en una copia temporal con los archivos entregados. **77/77 EditMode y 51/51 PlayMode**, sin errores de compilación C# en la ejecución final.
- EditMode comprobó las referencias, importación y pivotes de los 14 cuadros. PlayMode verificó la secuencia, el apoyo en una derrota aérea, la pose tendida estable, la ausencia de rotación y escala artificial, la recuperación apoyada, la protección y las regresiones de vidas, progreso y Game Over.

Los PNG de Death y Respawn muestran el sombrero en la espalda y Respawn termina en una postura de guardia. Al devolver el control se aplican las reglas de exploración y combate ya existentes. Conviene revisar el corte visual de vuelta a Idle, las diferencias de silueta entre caída y reposo, el contacto de manos y pies, y la lectura de los cuadros en la vista Game. Las pruebas verifican geometría y flujo, y la inspección interactiva queda pendiente.
