# LUFFY-005.1 — Cinemáticas de muerte, reaparición y Game Over

## 1. Auditoría

LUFFY-005 mantenía una sola máquina de estados de partida. Las derrotas intermedias suspendían los controles y reposicionaban a Luffy tras 0,8 s usando Crouch. La definitiva usaba Crouch inclinado, esperaba apoyo y centraba la cámara con el encuadre habitual. El HUD ya compartía vida, resistencia y vidas. Se conservaron el registro de progreso, la recarga autorizada por Game Over y el punto inicial. No se encontraron sprites específicos de derrota.

## 2. Arquitectura y archivos

| Archivo | Cambio |
| --- | --- |
| `Assets/_Game/Scripts/Player/DeathTimeline.cs` | Orden y transición única de impacto, caída, pausa, oscurecimiento y revelado. |
| `Assets/_Game/Scripts/Player/LuffyGameOverSequence.cs` | Ejecuta ambas variantes y espera apoyo antes de la pausa. |
| `Assets/_Game/Scripts/Player/LuffyDeathPose.cs` | Selecciona los estados nuevos y posiciona la pose visual con el punto inferior del sprite alineado al collider. |
| `Assets/_Game/Scripts/Player/DeathScreenFade.cs` | Dibuja el oscurecimiento entre el mundo y el HUD. |
| `Assets/_Game/Scripts/Player/LuffyDefeat.cs`, `LuffyAnimation.cs` | Gestionan cancelación de acciones, reaparición cubierta y devolución del control. |
| `Assets/_Game/Scripts/Combat/LuffyDefense.cs`, `DefenseTraining.cs`, `Assets/_Game/Scripts/Enemies/PirateSwordsman.cs` | Mantienen a Luffy fuera de combate hasta que se descubre la pantalla. |
| `Assets/_Game/Scripts/Camera/FollowCamera2D.cs` | Acercamiento suave de derrota final con el mismo recorte contra límites. |
| `Assets/_Game/Animations/Luffy/Luffy_DeathHit.anim`, `Luffy_DeathFall.anim`, `Luffy_DeathIdle.anim`, `Luffy_Respawn.anim` | Cuatro clips provisionales añadidos al controlador existente. |
| `Assets/_Game/Art/Characters/Luffy/Idle/Luffy_Idle_01.controller`, `Assets/_Game/Scenes/PrototypeMovement.unity` | Enlazan clips, presentación y oscurecimiento. |
| `Assets/_Game/Tests/EditMode/DeathTimelineTests.cs`, `Assets/_Game/Tests/PlayMode/LuffyMovementTests.cs` | Verifican orden, unicidad, fases de reaparición y derrota final. |

Los archivos nuevos incluyen sus `.meta`. Se conservaron el controlador asignado a Luffy, los clips aprobados y el registro existente de enemigos, oleadas, zonas y objetos.

## 3. Secuencias y parámetros

- **Temporal.** DeathHit → DeathFall → DeathIdle. Tras la pausa, la pantalla se oscurece completamente. Con el mundo cubierto, Luffy vuelve al inicio, se restauran los recursos y la cámara se recentra. Respawn acompaña el revelado. Los controles y los ataques dirigidos al jugador se habilitan al acabar y entonces empiezan los **2 s** de protección.
- **Definitiva.** DeathHit → DeathFall → DeathIdle. La cámara se acerca y centra dentro de los límites actuales. Tras la pausa, el fondo se oscurece parcialmente y se fija la pose. El HUD muestra **GAME OVER** y habilita R. El mundo conserva su estado hasta ese reinicio.

| Inspector | Valores iniciales |
| --- | --- |
| Luffy Game Over Sequence | Impacto **0,18 s**. Caída **0,55 s**. Pausa tendido **1 s**. Oscurecimiento y revelado **0,30 s** cada uno. Opacidad final **0,58**. |
| Luffy Game Over Sequence | Espera máxima de apoyo **1,5 s** durante la caída. Sin apoyo, la secuencia utiliza el último punto seguro registrado. |
| Follow Camera 2D | Tamaño ortográfico objetivo relativo **0,72**. Suavizado **0,45 s**. |
| Luffy Defeat | Protección al devolver control **2 s**. |

DeathHit usa dos cuadros existentes de Crouch. DeathFall y DeathIdle reutilizan una pose con rotación rígida del hijo visual y anclaje al suelo. Respawn usa dos cuadros de Idle. Se conserva la escala 1 y la geometría física del jugador. Quedan pendientes sprites específicos de reacción al golpe final, caída, cuerpo tendido y recuperación para reemplazar esta presentación.

## 4. Validación manual

1. Pierde la primera vida en la cubierta. Comprueba la reacción, la caída y aproximadamente un segundo tendido. Observa que el salto al inicio quede cubierto por el fundido. El panel debe mostrar dos vidas y ambas barras restauradas.
2. Prueba J y K al volver el control y un golpe de prueba durante la protección. Vuelve a la segunda cubierta para revisar que enemigos y fichas conserven su estado. Repite con la segunda vida.
3. Pierde la tercera vida cerca de un extremo y pulsa R durante la caída. La escena debe continuar en la cinemática. Revisa que la cámara se acerque sin cruzar los límites y que Luffy quede sobre la cubierta, sin cambiar de escala.
4. Tras el oscurecimiento parcial, comprueba **GAME OVER** y pulsa R. Verifica el inicio con tres vidas y el mundo restaurado.

## 5. Pruebas y pendientes

- Unity 6000.6.7f1 ejecutó las suites completas en una copia temporal con los archivos entregados. **73/73 casos EditMode y 50/50 PlayMode aprobados**, sin errores de compilación C#.
- Se verificaron el orden y la unicidad de ambas secuencias, la pausa tendido, el fundido, la reaparición cubierta, bloqueo y recuperación de controles, conservación del progreso, protección, zoom limitado, escala y posición del cuerpo, restricción de R y reinicio completo.
- La primera ejecución de PlayMode detectó una comparación exacta demasiado estricta para la escala mundial después de una rotación. Con una tolerancia de 0,001 se confirmó la escala unitaria y pasó toda la suite.

Queda pendiente la revisión interactiva del ritmo, el encuadre y la lectura de la pose provisional en la vista Game.
