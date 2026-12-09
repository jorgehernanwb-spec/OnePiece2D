# ALVIDA-011F — Clip Stagger de Alvida

Se importaron los cinco PNG originales de `ALVIDA-011F_5_Sprites_Stagger_Unity.zip` y se preparó un clip independiente de 0,90 s, sin bucle ni eventos. Se conservó el trabajo local de Hit.

## Archivos

| Ruta bajo `Assets/_Game/` | Cambio |
| --- | --- |
| `Art/Characters/Alvida/ALVIDA-011/Stagger/` | `Stagger_01.png` a `Stagger_05.png`, sus cinco metadatos y el metadato de la carpeta. RGBA de 768 × 512 px, Sprite Single, Full Rect, Point, sin compresión ni mipmaps, 206 PPU y pivote (384, 37) px desde abajo a la izquierda. |
| `Art/Characters/Alvida/ALVIDA-011/Alvida_Stagger.anim` | Clip y metadato. Cambios de pose a 0,00, 0,17, 0,36, 0,57 y 0,74 s, siguiendo el ritmo del GIF adaptado a 0,90 s. |
| `Tests/EditMode/AlvidaCombatAssetTests.cs` | Verifica los cinco sprites, sus tiempos e importación, y que el clip queda fuera del Animator de combate. |

## Integración pendiente

`AlvidaBoss` usa los estados Phase1, Phase2Transition, Phase2, Vulnerable y Defeated. Aunque otros ataques pueden enviar `HitReaction.Stagger` en `AttackHit`, el receptor de Alvida no usa ese dato para activar una fase de aturdimiento. El evento `Damaged` se usa para la reacción breve Hit durante daño ordinario. Vincular Stagger a esa señal introduciría una prioridad visual nueva frente a Hit y las fases del encuentro.

El clip queda disponible para previsualización y sin conexión al Animator de combate. Para conectarlo queda por definir qué condición existente debe iniciar esa reacción y qué estado visual retomar al finalizar. El controlador, el prefab, el código de combate, los 750 HP y las prioridades existentes se conservaron.

## Revisión visual

La silueta mide 411–428 px de alto con alfa ≥ 224, frente a 458 px en `Idle_01` y 455 px en `Hit_01`, que incluye marcas de reacción. La pose agachada y el agarre de la maza hacen más visible la diferencia al pasar de `Stagger_05` a Idle. Los cinco PNG comparten la fila de apoyo de Idle, índice 37 desde abajo, y el sombrero, la maza y las marcas de reacción tienen margen en ambos sentidos. Ningún píxel con alfa toca el perímetro del lienzo.

Sobre fondo oscuro se aprecia un filo claro alrededor de la silueta y la maza. La bota elevada de `Stagger_02` conserva el rojo frente a la otra bota morada. La base de la maza queda plana en 03 y 04 donde toca la línea de suelo. Se conservaron los PNG del paquete. Quedan pendientes el pulido de esos detalles, el cambio de agarre 05 → Idle y la aprobación del arte en Game View.

- [Cinco poses sobre fondos claro y oscuro](../Logs/ALVIDA-011F/Stagger-dos-fondos.png)
- [Comparación con Idle y Hit, y Flip X](../Logs/ALVIDA-011F/Stagger-comparacion-y-flip.png)
- [GIF de referencia del paquete](../Logs/ALVIDA-011F/ALVIDA-011F_Ciclo.gif)

## Pruebas y estado de Git

El 8 de diciembre de 2026 se ejecutaron ambas suites completas con Unity 6000.6.7f1 en una copia aislada. Las ejecuciones finales terminaron con código 0, sin omisiones ni casos inconclusos.

| Suite | Aprobadas | Fallidas | Informe |
| --- | ---: | ---: | --- |
| EditMode | 149/149 | 0 | [XML](../Logs/ALVIDA-011F/EditMode-final.xml) |
| PlayMode | 154/154 | 0 | [XML](../Logs/ALVIDA-011F/PlayMode.xml) |

La prueba de EditMode muestrea el inicio y el final de Stagger en una instancia del prefab, comprueba Flip X, muestrea Idle a continuación y verifica que el controlador de combate no contiene Stagger. Se repitió EditMode tras corregir la aserción de pertenencia y usar un objeto con Animator para el muestreo. PlayMode verificó las regresiones del combate y Hit con Stagger aún independiente. La corrección final solo afectó al caso de EditMode.

El trabajo queda local en `feature/alvida-boss` sobre `f36c129`, junto con los cambios de ALVIDA-011E. El stash de Coby sigue en `94cc8cd`. No se hizo commit, push, merge ni rebase.
