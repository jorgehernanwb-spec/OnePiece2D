# COBY-004 — Transparencia de Walk

La corrección se hizo en `fix/coby-walk-transparency`, creada desde `origin/main` en `ca89590`. La rama de Alvida y el stash de documentación de Coby se conservaron.

## Causa

Los ocho PNG Walk tienen canal alfa. El blanco del hueco entre las piernas y el gris claro junto a las suelas estaban en los propios archivos, con alfa 255. El residuo se distinguía sobre fondos oscuros y azules y se disimulaba sobre fondos claros. `ObserverPresentation` muestra un sprite por paso de la secuencia a 8 FPS. El prefab usa un único SpriteRenderer con tinte blanco neutro, y los cuadros comparten importación Sprite Single, filtro Point, alfa habilitado y **160 PPU**.

## Corrección

Se puso a cero el alfa únicamente en los píxeles del residuo en la zona inferior de `Walk_01.png` a `Walk_08.png`. La comparación píxel a píxel verificó que los canales RGB quedaron idénticos, que todo píxel cambiado pasó de alfa 255 a 0 y que el resto del alfa quedó intacto. Se conservaron el lienzo de **512 × 384 px**, los bloques PNG de color y resolución, los píxeles de los zapatos y sus posiciones, los archivos `.meta` y el pivote normalizado **(0,5; 0,1484375)**. El orden de cuadros, la cadencia de 8 FPS, la velocidad y la IA se conservaron.

| Cuadro | Píxeles del residuo transparentados |
| --- | ---: |
| Walk_01 | 284 |
| Walk_02 | 1430 |
| Walk_03 | 1581 |
| Walk_04 | 804 |
| Walk_05 | 954 |
| Walk_06 | 1263 |
| Walk_07 | 1304 |
| Walk_08 | 257 |

## Comparación visual

Se compararon los ocho cuadros antes y después sobre fondo oscuro, claro y azul. El fondo se ve a través del hueco existente y junto a las suelas en el ciclo corregido. La reproducción comparativa usa los mismos ocho cuadros a una cadencia media de 8 FPS.

- [Lámina antes/después](../Logs/COBY-004/COBY-004-Walk-antes-despues.png)
- [Ciclo comparativo en GIF](../Logs/COBY-004/COBY-004-Walk-ciclo.gif)

## Pruebas

La prueba de importación de Walk verificaba que el primer píxel opaco de la imagen coincidiera con el pivote. Ese píxel pertenecía al residuo gris. Ahora la prueba comprueba por separado el pivote, la fila de color de los zapatos en cada pose y la ausencia de residuo claro opaco en la región inferior. Los informes de Unity se guardan en `Logs/COBY-004/`. La comprobación gráfica se hizo con los PNG y el ciclo comparativo.


## Verificación al retomar el 8 de diciembre de 2026

La rama activa era `fix/coby-walk-transparency` en `ca89590`. Ya estaban corregidos los ocho PNG y ampliada la prueba EditMode de Walk. Se conservaron esos cambios. Se cotejaron los originales de la comparación con `HEAD` y las copias corregidas con los PNG actuales. La revisión de los ocho cuadros sobre fondo oscuro, claro y azul confirmó que el fondo se ve entre las piernas y junto a los zapatos. En total, 7.877 píxeles pasaron de alfa 255 a 0. Los canales RGB y el alfa de todos los demás píxeles coincidieron con los originales.

Las dos suites del 7 de diciembre se completaron con Unity 6000.6.7f1. Los 1.099 archivos de `Assets`, `Packages` y `ProjectSettings` de la copia que ejecutó Unity coinciden byte a byte con los del proyecto actual.

| Suite | Aprobadas | Fallidas | Omitidas | Informe |
| --- | ---: | ---: | ---: | --- |
| EditMode | 118/118 | 0 | 0 | [XML](../Logs/COBY-004/EditMode.xml) |
| PlayMode | 109/109 | 0 | 0 | [XML](../Logs/COBY-004/PlayMode.xml) |

El intento de repetir las suites el 8 de diciembre terminó antes de ejecutar pruebas. Unity informó que no había una licencia válida y devolvió el código 198 en ambos modos. Los registros del intento están en [EditMode.log](../Logs/COBY-004/revalidacion/EditMode.log) y [PlayMode.log](../Logs/COBY-004/revalidacion/PlayMode.log). Los informes y las comparaciones visuales se conservan localmente bajo `Logs/`, que está excluido de Git.

Se preservaron los archivos de GIT-007 y el stash de documentación de Coby (`94cc8cd`). La revisión no modificó Alvida ni los poderes especiales de Luffy. No se hizo commit, push ni merge.


## Cierre GIT-008

El 8 de diciembre de 2026 se repitieron las dos suites con Unity 6000.6.7f1, instalado por Unity Hub, y el servicio de licencias de la sesión autorizada. Se usó la copia de pruebas de COBY-004, cuyos archivos de juego, paquetes y configuración coincidían con los de la rama. Ambas ejecuciones terminaron con código 0. El error 198 del intento previo no se reprodujo.

| Suite | Aprobadas | Fallidas | Omitidas | Informe de GIT-008 |
| --- | ---: | ---: | ---: | --- |
| EditMode | 118/118 | 0 | 0 | [XML](../Logs/COBY-004/GIT-008/EditMode.xml) |
| PlayMode | 109/109 | 0 | 0 | [XML](../Logs/COBY-004/GIT-008/PlayMode.xml) |
