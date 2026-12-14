# ALVIDA-012 — Pulido visual de Alvida

El trabajo parte de GIT-011 (`3f6ab10`). Se revisaron los 47 PNG de las siete secuencias y se corrigieron 37. Antes de modificar los recursos se guardaron los originales y se prepararon láminas de referencia con Idle, una línea de suelo común y fondos oscuro, claro y azul. Se mantuvieron las dimensiones, los pivotes, los 206 PPU, los tiempos del Animator y los archivos de importación.

## Correcciones y pendientes

| Secuencia y PNG modificados | Corrección aplicada | Pendiente de revisión artística |
| --- | --- | --- |
| **Walk** · `Walk_01.png`–`Walk_08.png` | Traslación vertical de 1 px hacia arriba. Los ocho cuadros pasan de la fila de apoyo 36 a la 37 desde abajo, igual que Idle. Se conservan RGB, forma, altura y separación de las piernas. | Revisar la cadencia en Game View. El orden de los ocho cuadros y los 8 FPS se conservaron. |
| **Sweep** · `Sweep_01.png`–`Sweep_04.png` | Traslación vertical de 2 px hacia arriba. La fila de apoyo pasa de 35 a 37 y empalma con 05–08. Se atenuaron cuatro píxeles de borde en 03. | Retoque fino restante en sombrero, cabello y maza. El cambio de agarre de 08 a Idle necesita una pose de enlace o una revisión del dibujo. |
| **Smash** · `Smash_05.png`, `Smash_06.png` | Atenuación gradual de zonas grises identificadas junto al arco y al polvo de 05. Limpieza de residuo semitransparente entre las botas de 06. Se conservaron la maza, las botas y los trazos principales del efecto. | Parte del velo de 05 se superpone al trazo del arco y al polvo. Quedan un residuo fino en 06 y un salto de proporciones al volver a Idle. Limpiar por completo el efecto requiere separar el mate del dibujo. |
| **Impact** · `Impact_01.png`–`Impact_06.png` | Se retiraron los 560 píxeles de la línea aislada de 02, en las columnas 71–72. Se atenuaron puntos del contorno claro y se suavizaron las últimas cuatro filas del polvo de 04–05 en las zonas seleccionadas. | Quedan tramos del contorno claro unidos al arte y partes rectas en la base del polvo. Revisar el empalme 06 → Idle. |
| **Hit** · `Hit_01.png`–`Hit_04.png` | Se viraron a violeta oscuro los rojos localizados de las botas y se redujeron puntos claros de los bordes. Se conservaron el tamaño del dibujo y el resto de la paleta. | Suelas y base de la maza incompletas, cortes laterales en 02–04, huecos sin color en el pantalón de 04 y proporciones distintas al volver a Idle. Estas zonas requieren redibujo. |
| **Stagger** · `Stagger_01.png`–`Stagger_05.png` | Se redujo el alfa del filo claro exterior donde el borde tenía respaldo oscuro. La bota elevada de 02 pasó de roja a violeta, con sus sombras y alfa originales. | Quedan segmentos claros opacos, la base plana de la maza en 03–04 y el cambio de agarre de 05 a Idle. Stagger sigue como clip independiente. |
| **Defeat** · `Defeat_01.png`–`Defeat_08.png` | Se atenuaron píxeles claros del borde exterior. Se conservaron la maza desprendida, la escala y la silueta de la caída. `Defeat_08` sigue siendo la pose final. | En 08 el cuerpo queda algo elevado respecto de la cubierta mientras la maza sí la toca. La aparente tercera bota de 05 está unida al pantalón y retirarla requiere redibujarlo. Quedan el salto de la maza entre 04 y 06 y algunos tramos claros del borde. |

Las correcciones de transparencia se limitaron a regiones identificadas y píxeles de borde con respaldo oscuro. No se aplicó una eliminación general de blancos. Se verificaron las diferencias al nivel de píxel, descontando la traslación autorizada de Walk y Sweep. El respaldo intacto de los PNG y el [detalle por fotograma](../Logs/ALVIDA-012/verificacion-pixeles.csv) quedan bajo `Logs/ALVIDA-012/`.

## Comparaciones visuales

Idle se muestra a idéntica escala y con el mismo origen de apoyo. Walk conserva 459–460 px visibles de alto frente a 455–468 px en Idle. Sweep conserva las alturas de las poses originales. Las diferencias de silueta en Smash, Hit y las poses de caída siguen visibles y quedan registradas sin cambios de escala. La lámina invertida verifica el encuadre en ambas orientaciones.

| Secuencia | Comparación sobre fondo oscuro, claro y azul | Ciclo comparativo |
| --- | --- | --- |
| Walk | [Lámina](../Logs/ALVIDA-012/comparaciones/Walk-antes-despues.png) | [GIF](../Logs/ALVIDA-012/comparaciones/Walk-antes-despues.gif) |
| Sweep | [Lámina](../Logs/ALVIDA-012/comparaciones/Sweep-antes-despues.png) | [GIF](../Logs/ALVIDA-012/comparaciones/Sweep-antes-despues.gif) |
| Smash | [Lámina](../Logs/ALVIDA-012/comparaciones/Smash-antes-despues.png) | |
| Impact | [Lámina](../Logs/ALVIDA-012/comparaciones/Impact-antes-despues.png) | |
| Hit | [Lámina](../Logs/ALVIDA-012/comparaciones/Hit-antes-despues.png) | |
| Stagger | [Lámina](../Logs/ALVIDA-012/comparaciones/Stagger-antes-despues.png) | |
| Defeat | [Lámina](../Logs/ALVIDA-012/comparaciones/Defeat-antes-despues.png) | [GIF con una pausa de revisión en 08](../Logs/ALVIDA-012/comparaciones/Defeat-antes-despues.gif) |

[Comparación en ambas orientaciones con Idle](../Logs/ALVIDA-012/comparaciones/Flip-X.png)

Las comparaciones gráficas se hicieron con composiciones de los PNG. Las suites de Unity comprueban el comportamiento y las referencias. La aprobación del arte en Game View sigue pendiente de los retoques indicados.

## Pruebas y estado de Git

El 8 de diciembre de 2026 se ejecutaron ambas suites completas en una copia aislada con Unity 6000.6.7f1. Se verificó por hash que los 37 PNG de la copia probada coincidían con los del proyecto.

| Suite | Aprobadas | Fallidas | Informe |
| --- | ---: | ---: | --- |
| EditMode | 150/150 | 0 | [XML](../Logs/ALVIDA-012/EditMode.xml) |
| PlayMode | 154/154 | 0 | [XML](../Logs/ALVIDA-012/PlayMode.xml) |

Ambas suites terminaron con código 0, sin omisiones ni casos inconclusos. Pasaron las comprobaciones de sprites, metadatos y sincronización para los siete clips, además del remate real con Bazooka y la permanencia de la pose final. Los archivos de animación, el Animator, los metadatos, los prefabs y el código de juego quedaron intactos.

El árbol de trabajo de `feature/alvida-boss` contiene los 37 PNG modificados y este informe. HEAD y la referencia local de `origin/feature/alvida-boss` siguen en `3f6ab10`. Se conservó el stash de Coby, `94cc8cd`. No se hizo commit, push, merge ni rebase.
