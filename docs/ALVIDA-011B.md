# ALVIDA-011B — Barrido horizontal de Alvida

Los ocho PNG de `ALVIDA-011B_8_Sprites_Sweep_Unity.zip` se integraron en el Animator de Alvida. Se conservaron las imágenes del paquete y el trabajo local de ALVIDA-011A.

## Archivos

| Ruta bajo `Assets/_Game/` | Cambio |
| --- | --- |
| `Art/Characters/Alvida/ALVIDA-011/Sweep/` | `Sweep_01.png` a `Sweep_08.png`, sus ocho metadatos y el de la carpeta. RGBA de 768 × 512, Sprite Single, Full Rect, Point, sin compresión ni mipmaps, 206 PPU y pivote personalizado (384, 37) px desde abajo a la izquierda. |
| `Art/Characters/Alvida/ALVIDA-011/Alvida_Sweep.anim` | Clip y metadato. Ocho poses en una curva de sprites, 0,84 s de duración, sin bucle ni eventos. |
| `Art/Characters/Alvida/AlvidaMovementPreview.controller` | Estado Sweep. Los parámetros `Sweeping` y `SweepTime` gobiernan la entrada, la salida y el punto de muestreo del clip. |
| `Prefabs/AlvidaMovementPreview.prefab` | Componente de presentación disponible en las escenas que instancian el prefab. |
| `Scripts/Enemies/AlvidaSweepPresentation.cs` y su metadato | Conecta el Animator con las fases de Sweep. En la escena de movimiento, donde el prefab carece de combate, el componente se desactiva. |
| `Scripts/Enemies/AlvidaCombat.cs` | Expone a la presentación el progreso de la fase mediante una propiedad de solo lectura. |
| `Tests/EditMode/AlvidaCombatAssetTests.cs`, `Tests/EditMode/AlvidaMovementAssetTests.cs` y `Tests/PlayMode/AlvidaCombatTests.cs` | Comprueban importación, tiempos, estado, convivencia con Walk, 16 HP de daño, orientación y salida de Sweep. |

## Sincronización

| Fase del combate | Tramo del clip | Inicio de cada fotograma |
| --- | ---: | --- |
| Telegraph (`Anticipation`) | 0,00–0,36 s | 01 a 0,00 · 02 a 0,12 · 03 a 0,24 |
| Active | 0,36–0,52 s | 04 a 0,36 · 05 a 0,44 |
| Recovery | 0,52–0,84 s | 06 a 0,52 · 07 a 0,64 · 08 a 0,74 |

El combate conserva el control de las transiciones y el daño. La presentación traduce el progreso de la fase actual al tramo correspondiente del clip. Así, los cuadros 04–05 se muestran durante Active, y un cambio de fase o una cancelación también mueve o retira la pose. El estado vuelve a la locomoción al terminar. La orientación usa el `SpriteRenderer.flipX` que ya fija el combate, y el clip solo anima el sprite.

## Revisión visual

La maza pasa de la anticipación elevada en 03 al primer cuadro activo en 04, cruza al lado opuesto en 05 y baja hacia la pose de salida en 08. La comparación a igual escala muestra una silueta de 420–439 px de alto frente a 455–468 px en Idle y 459–460 px en Walk, con alfa ≥ 224. La flexión de las piernas reduce la altura durante el barrido y el regreso de 08 a Idle cambia el agarre y la altura de la maza. La fila inferior de la suela tiene índice 35 desde abajo en 01–04 y 37 en 05–08. Idle usa 37 y Walk 36.

La pose más ancha ocupa 557 px y la maza cabe en el lienzo al invertirla. Ningún píxel con alfa mayor que cero toca el borde del lienzo. En fondo claro y oscuro no se aprecia un halo ancho de humo. El recorte sigue siendo preliminar y quedan por aprobar en Game View los contornos finos del cabello, sombrero y maza, el cambio de dos píxeles en la suela y el empalme 08 → Idle. Se conservaron los PNG del paquete.

- [Ocho poses sobre fondo claro y oscuro](../Logs/ALVIDA-011B/Sweep-dos-fondos.png)
- [Comparación con Idle y Walk, transiciones y Flip X](../Logs/ALVIDA-011B/Sweep-comparacion-y-flip.png)
- [GIF de referencia del paquete](../Logs/ALVIDA-011B/ALVIDA-011B_Ciclo_Sweep.gif)

## Pruebas y estado de Git

El 8 de diciembre de 2026 se ejecutaron las suites completas en una copia aislada con Unity 6000.6.7f1. Ambas terminaron con código 0, sin omisiones ni casos inconclusos.

| Suite | Aprobadas | Fallidas | Informe |
| --- | ---: | ---: | --- |
| EditMode | 145/145 | 0 | [XML](../Logs/ALVIDA-011B/EditMode.xml) |
| PlayMode | 150/150 | 0 | [XML](../Logs/ALVIDA-011B/PlayMode.xml) |

PlayMode comprobó que los cuadros de Sweep corresponden a la fase actual, que el golpe conserva sus 16 HP de daño, que el sprite y el área de ataque miran hacia la izquierda cuando corresponde y que la cancelación abandona Sweep. Pasó también la regresión Walk → Idle.

El trabajo quedó local en `feature/alvida-boss` sobre `acf6964`. Se preservó el stash de Coby en `94cc8cd`. Los clips originales de Idle y Walk, los perfiles y hitboxes de combate, los poderes de Luffy y los sprites de Coby quedaron intactos. No se hizo commit, push, merge ni rebase.
