# ALVIDA-011D — Impact de Alvida

Se integraron seis PNG de `ALVIDA-011D_6_Sprites_Impact_Unity.zip`. Los PNG coinciden byte a byte con los del paquete. Se conservó el trabajo local de Walk, Sweep y Smash.

## Archivos

| Ruta bajo `Assets/_Game/` | Cambio |
| --- | --- |
| `Art/Characters/Alvida/ALVIDA-011/Impact/` | `Impact_01.png` a `Impact_06.png`, sus seis metadatos y el de la carpeta. RGBA de 768 × 512 px, Sprite Single, Full Rect, Point, sin compresión ni mipmaps, 206 PPU y pivote (384, 37) px desde abajo a la izquierda. |
| `Art/Characters/Alvida/ALVIDA-011/Alvida_Impact.anim` | Clip y metadato. Curva de seis sprites de 1,43 s, sin bucle ni eventos. |
| `Art/Characters/Alvida/AlvidaMovementPreview.controller` | Estado Impact, entrada con `Impacting`, muestreo con `ImpactTime` y salida hacia Idle al finalizar el ataque. |
| `Scripts/Enemies/AlvidaAttackPresentation.cs` | La presentación existente lee el progreso de Impact y selecciona el tramo correspondiente del clip. |
| `Tests/EditMode/AlvidaCombatAssetTests.cs` y `Tests/PlayMode/AlvidaCombatTests.cs` | Verifican los seis sprites, la duración, el muestreo por fase, la orientación, el daño y el regreso a Idle. |

## Sincronización

| Fase de combate | Tramo del clip | Inicio de cada fotograma |
| --- | ---: | --- |
| Telegraph (`Anticipation`) | 0,00–0,55 s | 01 a 0,00 · 02 a 0,22 · 03 a 0,44 |
| Active | 0,55–0,73 s | 04 a 0,55 |
| Recovery | 0,73–1,43 s | 05 a 0,73 · 06 a 1,08 |

El reloj de combate conserva las transiciones de fase y aplica los 24 HP de daño con la hitbox original. El Animator muestra el cuadro 04 durante toda la ventana activa y adapta los cuadros 05–06 a la recuperación vigente, incluida la reducción que ya aplica la fase 2. El clip anima únicamente el sprite y la orientación usa el `SpriteRenderer.flipX` existente.

## Revisión visual

- El último píxel visible de los seis PNG está en la fila de índice 37 desde abajo. Las botas visibles mantienen la referencia de suelo de Idle y la maza de 04 toca esa línea en ambas orientaciones. La [superposición del área activa](../Logs/ALVIDA-011D/Impact-04-area-activa.png) usa el tamaño y el centro de la hitbox original a 206 PPU.
- Con alfa ≥ 224, Impact mide 374–453 px de alto, frente a 455–468 px en Idle, 459–460 px en Walk, 420–439 px en Sweep y 398–420 px en las poses de Smash sin arco ni maza elevada. Las poses de impacto y polvo son las más bajas. El cuadro 06 mide 439 px y el regreso a Idle cambia la altura de la pose y la posición de la maza.
- Sobre fondo oscuro se aprecia una línea vertical aislada en el margen izquierdo de 02, en las columnas 71–72 desde la izquierda. También se ve un contorno claro fino alrededor de la silueta y de algunas partículas. El polvo de 04–05 es visible al reflejar el sprite, con un corte inferior recto en la línea de suelo. Ningún píxel con alfa toca el borde del lienzo.

Se conservaron los PNG, el pivote y la escala solicitados. Quedan pendientes la limpieza de los bordes, la revisión del polvo y la aprobación del empalme 06 → Idle en Game View. Las láminas comparan los PNG y las pruebas PlayMode comprueban el Animator en Unity.

- [Seis poses sobre fondo claro y oscuro](../Logs/ALVIDA-011D/Impact-dos-fondos.png)
- [Comparación con Idle, Walk, Sweep y Smash, y Flip X](../Logs/ALVIDA-011D/Impact-comparacion-y-flip.png)
- [GIF de referencia](../Logs/ALVIDA-011D/ALVIDA-011D_Ciclo_Impact.gif)

## Pruebas y estado de Git

El 8 de diciembre de 2026 se ejecutaron ambas suites completas con Unity 6000.6.7f1 en una copia aislada. EditMode y la ejecución final de PlayMode devolvieron código 0, sin omisiones ni casos inconclusos.

| Suite | Aprobadas | Fallidas | Informe |
| --- | ---: | ---: | --- |
| EditMode | 147/147 | 0 | [XML](../Logs/ALVIDA-011D/EditMode.xml) |
| PlayMode | 152/152 | 0 | [XML](../Logs/ALVIDA-011D/PlayMode-final.xml) |

La primera ejecución de PlayMode se interrumpió para corregir la aserción de orientación. La hitbox original de Impact cruza el origen de Alvida y la prueba final verifica la posición reflejada del centro. La suite final comprobó el cuadro 04 durante Active, el reflejo, los 24 HP de daño y el regreso a Idle. También pasaron las regresiones de Walk, Sweep y Smash.

El trabajo quedó local en `feature/alvida-boss` sobre `acf6964`. Se conservaron el stash de Coby (`94cc8cd`) y el trabajo de ALVIDA-011A, 011B y 011C. Se verificó por hash que los clips Walk, Sweep y Smash, el prefab y `AlvidaCombat.cs` quedaron intactos durante esta integración. No se hizo commit, push, merge ni rebase.
