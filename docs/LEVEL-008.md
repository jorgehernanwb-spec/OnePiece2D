# LEVEL-008 — Geometría y ambientación de las cubiertas

El primer arranque de Unity 6000.6.7f1 salió con código 198 por falta de una licencia válida. Al reanudar, la sesión existente de Unity reconoció la licencia y abrió la copia temporal de `Assets`, `Packages` y `ProjectSettings`. Antes de editar se compararon los hashes de los archivos versionados de esos tres directorios con el proyecto de trabajo y coincidieron todos. Las pruebas de línea base y el recorrido se completaron en esa copia.

## Distribución original

Coordenadas en unidades de mundo. Los intervalos describen los colliders de apoyo y las alturas corresponden a su cara superior.

| Tramo | Geometría | Aparición, actores y salida | Encuadre |
| --- | --- | --- | --- |
| `PrototypeMovement` | Piso inicial X −10 a 8, cubierta central X 9,2 a 24 y cubierta lejana X 25,2 a 36, a Y −1,15. Dos huecos de 1,2. Plataformas escalonadas con superficies a Y −0,35, 0,45 y 1,25, y dos apoyos de prueba del corpulento a Y −0,30 y 0,68. | Luffy en (−1,62, 0,48), Coby en (−4,15, −1,15), ficha inicial en X 0,5 y tres espadachines en X 10,25, 11,55 y 12,55. Objetivos de entrenamiento y piratas de prueba presentes. Salida en X 12,2, habilitada por la oleada. Presentación de Coby al inicio, aviso desde X 6,1 y reacción desde ese mismo X después de la oleada. | X −10 a 36, Y −4,8 a 7,2. |
| `PrototypeForwardDeck` | Piso X −3 a 11, a Y −1,15. Caída posible a la derecha. | Luffy en (−1,45, −0,20), pistolero en (8,5, −0,34), aviso desde X 3,2 y salida en X 10,1 tras la derrota del pistolero. | X −4 a 16, Y −4,8 a 7,2. |
| `PrototypeCargoDeck` | Piso X −3 a 11, a Y −1,15. Caída posible a la derecha. | Luffy en (−2,10, −0,20), pistolero en (8,5, −0,34) y salida en X 10,1 tras derrotarlo. | X −4 a 16, Y −4,8 a 7,2. |
| `PrototypeAftDeck` | Piso X −3 a 11, a Y −1,15. Caída posible a la derecha. | Luffy en (−1,80, −0,20), pistolero en (8,5, −0,34) y acceso a la arena en X 10,1 tras derrotarlo. | X −4 a 16, Y −4,8 a 7,2. |

Las cuatro escenas tienen una cámara ortográfica con tamaño nominal 5, seguimiento con zona muerta y límites ajustados al encuadre, fondo de color y plataformas con presentación provisional. La reaparición por caída usa el punto de entrada del tramo y se activa bajo Y −6. Luffy usa un collider de 0,56 × 1,65, velocidad de marcha 4 y velocidad inicial de salto 7. El sprite de reposo inspeccionado usa 192 PPU. Las tres salidas posteriores al primer tramo tienen el mismo tamaño de área de interacción de 1,4 × 1,8 que la salida inicial. Coby usa su prefab de observador en la primera cubierta.

## Propuesta de composición

Usar madera cálida, hierro oscuro y cuerda clara en las cuatro zonas. Separar cielo y mar, arquitectura, bordes transitables y actores mediante órdenes de renderizado verificables. Reservar el mayor contraste de madera para la superficie de apoyo y las marcas de salida. Mantener las siluetas decorativas detrás de actores, cajas interactivas y diálogos. Los elementos de ambientación deben carecer de colliders.

| Tramo | Diseño propuesto | Dependencias a comprobar en PlayMode |
| --- | --- | --- |
| Inicial | Mar abierto, tablones, barandillas que terminan en cada borde del hueco, silueta parcial de vela y cubierta central despejada. | Salto completo, cruce y recuperación de Coby, tres espadachines, alcance del aviso y accesibilidad del primer paso tras la oleada. |
| Proa | Perfil elevado de la roda al fondo, cabos oblicuos y barandillas con vista abierta al mar. | Línea de tiro, retirada del pistolero, acceso al extremo y reaparición tras caída. |
| Bodegas | Vigas y costillas del casco, faroles y almacenamiento al fondo, con contraste de silueta sobre el corredor jugable. | Distinguir carga decorativa de cualquier objeto interactivo, visibilidad de amenazas y continuidad del paso. |
| Popa | Galería de mando, escalera secundaria al fondo y marco naval reconocible en la salida hacia la arena. | Visibilidad del pistolero, objeto de salida legible y carga única de la arena. |

## Implementación

Cada escena usa un sprite ambiental opaco detrás de los personajes, los indicadores de salida y los paneles narrativos. Se mantienen diferenciados el cielo y el mar, la arquitectura de fondo y los bordes de apoyo. Los tablones se alinearon con las plataformas originales y el borde claro termina en cada hueco. Se amplió el ancho del fondo para que la captura a 16:9 cubra el margen que puede mostrar la cámara al renderizar con una relación de aspecto diferente de la ventana de Unity.

| Tramo | Cambios de presentación |
| --- | --- |
| Inicial | Cubierta abierta, mar, mástiles, vela, jarcia y barandillas cortadas en los huecos. Los dos huecos conservan su ancho de 1,2 unidades y los cinco apoyos elevados conservan sus alturas. El acceso a proa se enmarca con un pasaje de madera. |
| Proa | Roda elevada al fondo, cabos tensados, barandillas y vista al mar. El pistolero conserva el corredor plano y el marco del acceso señala el descenso a bodegas. |
| Bodegas | Vigas y costillas de madera, portillos, faroles y carga apilada. Las cajas y barriles añadidos son parte del fondo y quedan detrás de los actores. |
| Popa | Galería de mando elevada en el fondo, escalera de servicio, portillos y faroles. El acceso a la arena conserva el indicador de disponibilidad dentro de un marco señalizado. |

Los fondos se dibujaron para el proyecto a 32 píxeles por unidad con muestreo Point. El de la primera cubierta mide 1.984 × 384 y los otros tres, 1.152 × 384. Los sprites y sus metadatos están en `Assets/_Game/Art/ShipDecks/`. Los personajes conservan sus recursos, importación y escala. La decoración carece de colliders. La escalera de la popa y las alturas de la roda pertenecen a la arquitectura del fondo.

La comparación de las cuatro escenas con GIT-026 coincide después de descontar los sprites nuevos y la desactivación de los renderizadores de suelo provisionales. Permanecen los colliders, plataformas, apariciones, cámara, HUD, zonas narrativas y referencias de transición. Coby, enemigos, objetos interactivos y combate reutilizan sus componentes existentes. Se añadió una prueba EditMode por cubierta para comprobar importación, cobertura de cámara, orden de renderizado, ausencia de colliders en la ambientación y unicidad de cámara y HUD. [Comparación de escenas](../Logs/LEVEL-008/geometry-verification.txt)

## Validación

| Ejecución | Línea base reanudada | Final |
| --- | ---: | ---: |
| EditMode completo | [156/156](../Logs/LEVEL-008/baseline/resume-EditMode.xml) | [160/160](../Logs/LEVEL-008/final/EditMode.xml) |
| PlayMode completo | [164/164](../Logs/LEVEL-008/baseline/resume-PlayMode.xml) | [164/164 sin gráficos](../Logs/LEVEL-008/final/PlayMode.xml) |
| Victoria y reinicio con Enter | [1/1](../Logs/LEVEL-008/baseline/resume-victory.xml) | [1/1](../Logs/LEVEL-008/final/victory.xml) |
| Game Over y reinicio con R | [1/1](../Logs/LEVEL-008/baseline/resume-negative.xml) | [1/1](../Logs/LEVEL-008/final/negative.xml) |
| Aviso antes del hueco | [1/1](../Logs/LEVEL-008/baseline/resume-warning.xml) | [1/1](../Logs/LEVEL-008/final/warning.xml) |
| Lectura a velocidad normal | — | [1/1](../Logs/LEVEL-008/final/readability.xml) |

Cada etapa pasó la ruta de victoria con cámara y teclado antes de avanzar a la siguiente. En la primera cubierta se comprobó además el aviso antes del salto. La primera captura de proa mostró una franja lateral del fondo de cámara. Se amplió el ancho de la ambientación y se repitió la ruta, con el aviso y el encuentro completos dentro del encuadre. [Inicial](../Logs/LEVEL-008/stages/PrototypeMovement/victory.xml) · [Proa](../Logs/LEVEL-008/stages/PrototypeForwardDeck/victory.xml) · [Bodegas](../Logs/LEVEL-008/stages/PrototypeCargoDeck/victory.xml) · [Popa](../Logs/LEVEL-008/stages/PrototypeAftDeck/victory.xml)

El primer PlayMode final con D3D11 aprobó 162/164. La comprobación del medidor de defensa al llegar a bodegas midió 82,110 frente a 81,518 ± 0,5. El traspaso comparte el mismo medidor y la recuperación por fotograma continúa en destino. La prueba de desactivación de Bazooka en su escena de pruebas agotó la espera de la pose exacta 5, que ocupa solo un cuarto de la extensión. Ambos resultados son compatibles con una variación de la cadencia de fotogramas. Las dos pruebas aprobaron en la suite sin gráficos y en el reintento focalizado con D3D11, con la misma lógica y aserciones. [Informe D3D11 inicial](../Logs/LEVEL-008/final/PlayMode-D3D11-initial.xml) · [Reintento D3D11](../Logs/LEVEL-008/final/PlayMode-D3D11-focused.xml)

La comparación de 1.480 entradas de prueba detectó una diferencia de serialización en la lista de ajustes de ejecución de URP de la copia temporal. Unity vacía esa lista al serializar en el editor y la vuelve a poblar para un build. El archivo URP del espacio de trabajo conserva su contenido original y los recursos, escenas y pruebas de LEVEL-008 coinciden byte por byte con la copia validada. [Comparación de entradas](../Logs/LEVEL-008/final/input-comparison.txt) · [Diferencia de URP](../Logs/LEVEL-008/final/urp-serialization.diff)

En GIT-027 se repitió PlayMode completo con D3D11 en Unity 6000.6.7f1. Aprobó **164/164**, incluidas `DeckTransitionTests.AllObjectivesOpenOneWayExitsAndArenaRestartStartsAFreshRun` y `LuffyBazookaTests.DisablingClosesBothPairsAndSceneReloadDiscardsTheLayers`. La repetición usó los mismos recursos, código y aserciones que LEVEL-008. [XML de GIT-027](../Logs/LEVEL-008/GIT-027/PlayMode-D3D11.xml) · [Registro de Unity](../Logs/LEVEL-008/GIT-027/PlayMode-D3D11.log)

El recorrido final con teclado simulado completó las cinco conversaciones y derrotó las oleadas y los pistoleros antes de abrir las cuatro salidas con E. Llegó a la arena con 88 HP, una vida y 19,6 PE en el registro de carga. Alvida empezó con 750 HP, pasó por las dos fases y quedó Vulnerable con 1 HP. La sonda registró un Bazooka fallido, el impacto válido, un único evento `Defeated`, `Defeat_08`, el cierre y el reinicio con Enter. La ruta negativa comprobó la caída, la reaparición en la arena, Game Over y el reinicio con R. En la comprobación de lectura una línea permaneció visible durante 3,20 segundos reales. [Victoria](../Logs/LEVEL-008/final/victory/recorrido-teclado.txt) · [Game Over](../Logs/LEVEL-008/final/negative/recorrido-teclado.txt) · [Lectura](../Logs/LEVEL-008/final/readability/recorrido-teclado.txt)

## Capturas comparativas

Las imágenes proceden de la cámara de juego en PlayMode, a 960 × 540. La sonda registra la escena, posición, HP, vidas y energía en cada punto de captura.

| Encuadre | Antes | Después |
| --- | --- | --- |
| Cubierta inicial y Coby | [Antes](../Logs/LEVEL-008/baseline/resume-victory/01-inicio.png) | [Después](../Logs/LEVEL-008/final/victory/01-inicio.png) |
| Primer hueco y aviso | [Antes](../Logs/LEVEL-008/baseline/resume-warning/N2-aviso-antes-del-hueco.png) | [Después](../Logs/LEVEL-008/final/warning/N2-aviso-antes-del-hueco.png) |
| Zona de los tres espadachines | [Antes](../Logs/LEVEL-008/baseline/resume-victory/02-cubierta-central.png) | [Después](../Logs/LEVEL-008/final/victory/02-cubierta-central.png) |
| Llegada a proa | [Antes](../Logs/LEVEL-008/baseline/resume-victory/05-llegada-segundo.png) | [Después](../Logs/LEVEL-008/final/victory/05-llegada-segundo.png) |
| Proa y pistolero | [Antes](../Logs/LEVEL-008/baseline/resume-victory/N4-pistolero.png) | [Después](../Logs/LEVEL-008/final/victory/N4-pistolero.png) |
| Llegada a bodegas | [Antes](../Logs/LEVEL-008/baseline/resume-victory/09-llegada-bodegas.png) | [Después](../Logs/LEVEL-008/final/victory/09-llegada-bodegas.png) |
| Carga y encuentro de bodegas | [Antes](../Logs/LEVEL-008/baseline/resume-victory/10-objetivo-bodegas.png) | [Después](../Logs/LEVEL-008/final/victory/10-objetivo-bodegas.png) |
| Llegada a popa | [Antes](../Logs/LEVEL-008/baseline/resume-victory/13-llegada-popa.png) | [Después](../Logs/LEVEL-008/final/victory/13-llegada-popa.png) |
| Acceso a la arena | [Antes](../Logs/LEVEL-008/baseline/resume-victory/15-salida-arena.png) | [Después](../Logs/LEVEL-008/final/victory/15-salida-arena.png) |
| Cierre del nivel | [Antes](../Logs/LEVEL-008/baseline/resume-victory/27-fin-del-nivel.png) | [Después](../Logs/LEVEL-008/final/victory/27-fin-del-nivel.png) |

## Estado y pendientes

LEVEL-008 se implementó en `feature/alvida-boss` sobre GIT-026, `672c19aaac030b72f109f63eb22d9c5a2acf1526`. Modifica las cuatro escenas y `DeckTransitionAssetTests.cs`, y añade los sprites, sus metadatos y este documento. `AlvidaCombatPreview.unity` conserva la diferencia local previa, que incluye los datos de cámara URP y la opción de gasto de prueba. `ProjectSettings.asset` y `AlvidaArena.unity` permanecen intactos. El stash de Coby sigue en `94cc8cd59a06e760290b0b2187db73a40a92f0a8`.

Quedan para etapas posteriores la oclusión de Coby con Alvida en la arena, el evento sin función de `AlvidaIdlePreview`, el pulido de Gatling y Bazooka y la revisión de los indicadores provisionales del entrenamiento inicial.
