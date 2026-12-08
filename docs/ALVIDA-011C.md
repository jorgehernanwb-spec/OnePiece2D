# ALVIDA-011C — Smash de Alvida

Se integraron los ocho PNG de `ALVIDA-011C_8_Sprites_Smash_Unity.zip` en el Animator de Alvida. Se conservó el trabajo local de Walk y Sweep. El clip usa el reloj del combate y el ataque conserva sus 30 HP de daño y su hitbox original.

## Archivos

| Ruta bajo `Assets/_Game/` | Cambio |
| --- | --- |
| `Art/Characters/Alvida/ALVIDA-011/Smash/` | `Smash_01.png` a `Smash_08.png`, sus ocho metadatos y el metadato de la carpeta. RGBA de 768 × 512, Sprite Single, Full Rect, Point, sin compresión ni mipmaps, 206 PPU y pivote (384, 37) px desde la esquina inferior izquierda. |
| `Art/Characters/Alvida/ALVIDA-011/Alvida_Smash.anim` | Clip y metadato. Curva de ocho sprites de 1,40 s, sin bucle ni eventos. |
| `Art/Characters/Alvida/AlvidaMovementPreview.controller` | Estado Smash, entrada mediante `Smashing`, muestreo mediante `SmashTime` y salida hacia Idle al terminar o cancelar el ataque. |
| `Scripts/Enemies/AlvidaAttackPresentation.cs` y su metadato | El componente antes llamado `AlvidaSweepPresentation` ahora presenta Sweep y Smash. Conserva su GUID y el muestreo de Sweep. |
| `Prefabs/AlvidaMovementPreview.prefab` | Actualiza el nombre del componente de presentación compartido. |
| `Tests/EditMode/AlvidaCombatAssetTests.cs` y `Tests/PlayMode/AlvidaCombatTests.cs` | Cubren la importación y los tiempos de Smash, los cuadros activos 04 y 05, Flip X, daño y regreso a Idle. Se conservan los casos de Sweep. |

## Sincronización

| Fase de combate | Tramo del clip | Inicio de los fotogramas |
| --- | ---: | --- |
| Telegraph (`Anticipation`) | 0,00–0,70 s | 01 a 0,00 · 02 a 0,20 · 03 a 0,44 |
| Active | 0,70–0,82 s | 04 a 0,70 · 05 a 0,75 |
| Recovery | 0,82–1,40 s | 06 a 0,82 · 07 a 1,01 · 08 a 1,20 |

El componente toma el progreso de la fase actual y lo convierte en una posición dentro del tramo correspondiente del clip. En fase 2, los cuadros 06–08 se ajustan a la recuperación reducida que ya calcula el jefe. El cuadro 05 muestra el contacto en el arte. La ventana lógica de daño comienza en Active, tal como estaba implementada. La orientación sigue el `flipX` que establece el combate.

## Revisión visual

- **04, maza levantada.** La punta más alta conserva 8 px transparentes hasta el borde superior. La maza entra en el lienzo normal e invertido y su contorno superior se ve completo.
- **05, partículas.** El arco y el polvo se conservan visibles en ambas orientaciones. El alfa llega hasta la fila de índice 14 desde abajo, 23 px por debajo de la línea del pivote. Sobre el fondo oscuro se aprecia un velo gris junto al arco y al polvo. También se ve residuo semitransparente entre las botas en varios cuadros, especialmente en 06.
- **Escala y apoyo.** Con alfa ≥ 224, los cuadros sin arco o maza elevada miden 398–420 px de alto, frente a 455–468 px en Idle y 420–439 px en Sweep. La pose de Smash es más compacta incluso a 206 PPU. En 04→05 cambian la zancada y la línea visible del efecto. En 08→Idle se nota el salto de proporciones y la maza vuelve a levantarse. Quedan pendientes la limpieza del alfa y la aprobación de esos empalmes en Game View.

Se conservaron los PNG importados, el pivote y la escala. La revisión visual se hizo sobre composiciones de los PNG; PlayMode comprueba el comportamiento del Animator y el reflejo en Unity.

- [Ocho poses sobre fondos claro y oscuro](../Logs/ALVIDA-011C/Smash-dos-fondos.png)
- [Comparación con Idle y Sweep, maza, partículas y Flip X](../Logs/ALVIDA-011C/Smash-comparacion-y-flip.png)
- [GIF de referencia del paquete](../Logs/ALVIDA-011C/ALVIDA-011C_Ciclo_Smash.gif)

## Pruebas y estado de Git

El 8 de diciembre de 2026 se ejecutaron ambas suites completas con Unity 6000.6.7f1 en una copia aislada. Las dos terminaron con código 0, sin omisiones ni casos inconclusos.

| Suite | Aprobadas | Fallidas | Informe |
| --- | ---: | ---: | --- |
| EditMode | 146/146 | 0 | [XML](../Logs/ALVIDA-011C/EditMode.xml) |
| PlayMode | 151/151 | 0 | [XML](../Logs/ALVIDA-011C/PlayMode.xml) |

PlayMode comprobó que los cuadros 04 y 05 aparecen durante Active, la orientación izquierda se refleja, el daño se aplica una vez y el Animator vuelve a Idle. También pasaron la regresión visual de Sweep y las pruebas de Impact, Walk y de los poderes de Luffy.

El trabajo quedó local en `feature/alvida-boss` sobre `acf6964`. Se preservaron ALVIDA-011A, ALVIDA-011B y el stash de Coby en `94cc8cd`. El código de combate, las hitboxes, los poderes de Luffy y los sprites de Coby quedaron intactos durante esta integración. No se hizo commit, push, merge ni rebase.
