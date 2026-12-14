# LEVEL-012B — Reestructuración definitiva del barco

## Resultados de la reanudación del 14 de diciembre de 2026

Unity 6000.6.7f1 reconoció la licencia. Se mantuvo la base `21c65b7ef64af9806d962b732506011b7968da62` con las correcciones locales existentes. No se modificaron los scripts del proyecto durante la reanudación. Los resultados siguientes actualizan los pendientes del primer intento.

| Validación | Resultado |
| --- | --- |
| [EditMode](../Logs/Stab/Retoma/EditMode.xml) | 164/164 |
| [PlayMode sin gráficos](../Logs/Stab/Retoma/Headless.xml) | 176/176 |
| [PlayMode Direct3D 11](../Logs/Stab/Retoma/D3D11.xml) | 176/176 |
| [Coby](../Logs/Stab/Retoma/Coby.xml) | 19/19, incluidas ambas regresiones |
| Bazooka sin gráficos | 10/10 procesos independientes, uno por ejecución, sin reintentos |
| [Recorrido por teclado D3D11](../Logs/Stab/Retoma/victory-refined-adaptive-kite-retoma/Journey.xml) | 1/1 |
| Sonda adicional de accesos | [Primer intento](../Logs/Stab/Retoma/Access.xml) 0/1. [Recorrido enlazado corregido](../Logs/Stab/Retoma/AccessLinked.xml) 1/1 |

El [índice de resultados](../Logs/Stab/Retoma/resultados.csv) registra hora UTC, conteos y SHA-256 de cada XML. Los archivos Bazooka01 a Bazooka10 incluyen un XML y un log por arranque en [Retoma](../Logs/Stab/Retoma/). Cada proceso ejecutó únicamente `DisablingClosesBothPairsAndSceneReloadDiscardsTheLayers`. La corrección pasó en ambas suites completas. No se obtuvo una traza de la ejecución histórica que perdió la pose.

El [recorrido completo](../Logs/Stab/Retoma/victory-refined-adaptive-kite-retoma/recorrido-teclado.txt) usó teclado desde Jugar, con paso de captura de 0,01 s y tiempo normal para el cierre. Se comprobaron cuatro transiciones, cinco conversaciones, 38 piratas, ambas fases de Alvida y su estado vulnerable a 1 HP. Tras fallar un Bazooka fuera de alcance, el remate produjo un único Defeated. Luffy terminó con 33,5 HP y una vida. El diálogo duró 3,20 s y Enter reinició la partida.

En la sonda adicional se aislaron los accesos resolviendo los combates por prueba. El primer intento agotó 9 s antes de la primera rampa. Recorrer 39,25 unidades a 4 unidades/s requiere al menos 9,81 s. Se separaron aproximación y ascenso, se enlazaron las plantas y se actualizaron en la copia temporal las oleadas superiores a 6 y 8. Tras parar, retroceder y reanudar el ascenso, Coby alcanzó los tres descansos a Y −0,49 y recuperó la distancia de 2,5 en las cuatro salidas. El registro muestra rechazos del salto seguidos de ascenso a pie. [Posiciones de ambos personajes](../Logs/Stab/Retoma/AccessLinked/recorrido-teclado.txt)

### Compilación de desarrollo Windows x64

Unity terminó con código 0. Se verificaron la arquitectura AMD64 (PE 0x8664), los seis archivos level0 a level5 y las rutas de las seis escenas en globalgamemanagers. La copia de compilación coincidía con los 1.584 archivos versionados de Assets, Packages y ProjectSettings antes de agregar el método temporal de compilación. El recorrido se ejecutó en PlayMode. Queda pendiente la prueba manual del ejecutable.

`C:\Proyectos\OnePiece2D\one piece\Builds\LEVEL-012B-Stab-DEV-20261214-135144\One Piece 2D.exe`

[Verificación y SHA-256](../Logs/Stab/Retoma/windows-check.txt) · [Registro de compilación](../Logs/Stab/Retoma/Windows-build-final.log)

## Primer intento de estabilización local del 14 de diciembre de 2026

Rama `feature/alvida-boss`, base `21c65b7ef64af9806d962b732506011b7968da62`, Unity 6000.6.7f1. Esta revisión parte de [LEVEL-012A-Final](LEVEL-012A-Final.md), con 38 piratas y Alvida. Las cifras, pruebas y candidatas de las secciones históricas no validan estos cambios.

### Seguimiento en escaleras

El [registro enlazado](../Logs/LEVEL-012B/views-linked/recorrido-teclado.txt) muestra a Coby detenido en X 30,08 y 30,09, Y −1,15 en las plantas primera y cuarta. En [otra ejecución](../Logs/LEVEL-012B/views-delivery/recorrido-teclado.txt) alcanzó X 32,61 e Y −0,49. Las dos rampas derechas y la izquierda reflejada comparten un perfil que sube 0,03 en 0,42 unidades y luego 0,63 en 1,80.

El paso horizontal mantenía Y constante. Si la comprobación del salto llegaba tarde, el borde delantero de la caja de 0,36 ya penetraba en la pendiente. Al reproducir las dos posiciones con el perfil actual, el terreno superó la base del barrido del salto en 0,017 y 0,0205 unidades. Adelantar el despegue cambia el resultado. Con el paso bloqueado y ambos personajes quietos, el observador reutilizaba el rechazo de la ruta. Es un diagnóstico geométrico pendiente de confirmación en Physics2D. [Cálculo](../Logs/Stab/model.txt)

En `Assets/_Game/Scripts/Npc/ObserverMotor.cs`, el paso consulta el suelo bajo el siguiente centro y el borde delantero, limita la pendiente a 0,4 y adapta la parte inferior del barrido a la elevación de los extremos. Conserva el techo de la caja y usa MovePosition con el desplazamiento calculado. El cambio se aplica a las superficies transitables del motor. Conviene comprobar también obstáculos bajos y bordes. Se conservan la planificación de saltos, el miedo, la observación, los diálogos, las velocidades y las distancias de seguimiento.

En `Assets/_Game/Tests/PlayMode/LuffyMovementTests.cs` se añadieron dos pruebas con el perfil del barco en una zona aislada. `CobyWalksShipStairsInBothDirectionsAfterStoppingAndReversing` comprueba las dos orientaciones, pausa, inversión, velocidad normal y recuperación, altura y desplazamiento por paso. `CobyResumesFollowingFromBlockedShipStairTakeoff` coloca a ambos personajes en la disposición registrada y exige que Coby llegue al descanso y recupere la separación de 2,5. La primera prueba controla el motor directamente. El recorrido por teclado sigue pendiente.

### Bazooka

El [fallo histórico](../Logs/LEVEL-012A-Final/tests-entrega/PlayMode.xml) ocurrió en `DisablingClosesBothPairsAndSceneReloadDiscardsTheLayers`. La fase avanza en FixedUpdate y LuffyAnimation presenta las capas en LateUpdate. La exposición 5 corresponde al segundo cuarto de una extensión de 80 ms. Un fotograma de 40 ms puede pasar de 4 a 6 y varias consultas de física pueden leer la misma presentación. La pose depende del progreso de la fase, sin transición del Animator. El modelo reproduce el salto de muestra. Falta una traza de la ejecución original para descartar otras causas.

Solo cambió `Assets/_Game/Tests/PlayMode/LuffyBazookaTests.cs`. La prueba usa el paso de captura de 10 ms ya usado en la prueba de poses y restaurado por UnityTearDown. Comprueba la entrada en extensión y observa cada fotograma hasta la pose exacta 5, con el límite existente de nueve segundos. Saltarse la pose falla la prueba. Se mantienen las comprobaciones de desactivación, impactos, capas y recarga. No se alteró el combate ni el remate obligatorio contra Alvida.

### Registro de esta revisión

| Comprobación | Resultado |
| --- | --- |
| [Modelo de la rampa](../Logs/Stab/sweep.txt) | 800 tramos y 31 447 pasos simulados a 3,4 y 4,25 unidades/s. Margen mínimo muestreado de 0,02174. Sin Physics2D. |
| Compilación independiente con Roslyn de Unity | Primer intento fallido por lista antigua de fuentes sin ShipMenus.cs. Tras enumerar los scripts actuales, compilación intermedia y [final](../Logs/Stab/compile-final.log) correctas de Game.Runtime y Game.Tests.PlayMode. 70 advertencias en la final. |
| [Sonda de Bazooka a 10 fps](../Logs/Stab/slow.log) | Editor detenido con código 198 antes de recoger trazas. |
| [EditMode](../Logs/Stab/EditMode.log), [PlayMode D3D11](../Logs/Stab/D3D11.log), [PlayMode sin gráficos](../Logs/Stab/Headless.log) | Tres arranques con código 198. Ninguna suite llegó a ejecutarse. |
| [Coby](../Logs/Stab/Coby.log) y [Bazooka aislado](../Logs/Stab/Bazooka01.log) | Ambos arranques terminaron con 198. Cero de diez ejecuciones independientes completadas. |
| Recorrido y Windows x64 | Pendientes. Sin ejecutable nuevo. |

El Editor informó que no encontró una licencia válida en los seis arranques. Unity Hub tampoco se pudo iniciar desde la ruta habitual. Tras restablecer la licencia hay que ejecutar todas las validaciones sobre la versión final, guardar cada XML y registro por separado, incluidas las diez invocaciones independientes sin gráficos, y compilar únicamente si los resultados son satisfactorios.

Se conservó la modificación local de `AlvidaCombatPreview.unity` con SHA-256 `58DB4C25606372C595FA8C3DB179FCA691B7E5B07C7C731FD61721BDD9C35C36`. La comprobación global de espacios detectó ocho líneas preexistentes en esa escena. Los archivos de esta revisión pasan git diff --check. No se editaron escenas, prefabs, distribución, estadísticas ni arena.

### Validación manual pendiente

1. Abrir ShipMainMenu, elegir Jugar y recorrer los cuatro interiores. Comprobar los cinco diálogos con F y los cuatro accesos con E.
2. En cada rampa subir con A o D en tramos breves y luego de forma continua. Parar a mitad, retroceder, volver a subir y esperar arriba. Repetir dejando más de cuatro unidades de separación y tras un episodio de miedo. Verificar que Coby vuelve a seguir, alcanza el descanso cuando hay espacio y mantiene la separación sin saltos de posición. Revisar también el acceso plano de la segunda planta.
3. Derrotar a los 38 piratas, comprobar ambas oleadas superiores y llegar a la arena. Pasar por ambas fases de Alvida, verificar que a 1 HP resiste otros ataques y un Bazooka fuera de alcance. Rematar con U dentro del alcance, comprobar el cierre y reiniciar con Enter.

## Registro histórico de la reestructuración

Unity 6000.6.7f1. Rama `feature/alvida-boss`. Base local `74ef27b2cedf8f2291c3c2c250131c2161e8d847`.

## Geometría del recorrido

| Escena | Piso y dirección | Ancho del suelo | Aparición → acceso | Enemigos obligatorios |
| --- | --- | ---: | --- | --- |
| PrototypeMovement | Bodega inferior, izquierda → derecha | 46 u | −8,20 → 34,20. Escalera derecha | 4 espadachines, 2 corpulentos, 2 pistoleros |
| PrototypeForwardDeck | Habitación derecha, derecha → izquierda | 25 u | 13,50 → −8,50. Puerta izquierda | 4 espadachines, 2 corpulentos, 2 pistoleros |
| PrototypeCargoDeck | Habitación izquierda del mismo piso, derecha → izquierda | 25 u | 13,50 → −8,20. Escalera izquierda | 4 espadachines, 2 corpulentos, 2 pistoleros |
| PrototypeAftDeck | Interior superior, izquierda → derecha | 46 u | −8,20 → 34,20. Escalera derecha | 4 espadachines, 2 corpulentos, 2 pistoleros al entrar, más 3 espadachines y 2 pistoleros |
| AlvidaArena | Cubierta exterior | Geometría existente | Entrada en x=−4,15, sobre la cubierta principal | Alvida |

Cada interior tiene un suelo físico único a y=−1,15, con límites de movimiento dentro del collider. Se retiraron el campo de entrenamiento y sus plataformas, blancos e indicadores del capítulo. Las tres escaleras tienen un perfil físico continuo bajo seis peldaños de madera y un descanso de 0,66 u de altura. Los accesos usan el comando E, requieren apoyo en el suelo y comprueban el objetivo del tramo. Las dos habitaciones intermedias tienen el mismo nivel de piso y el mismo sentido de recorrido. La cámara sigue y encuadra el nuevo ancho de cada sala.

## Encuentros y continuidad

Hay 37 piratas obligatorios y Alvida. Los ocho iniciales de cada interior están activos desde la entrada. Están repartidos por distancia, con parejas de espadachines usando el coordinador existente y pistoleros cuya reacción empieza cuando el jugador entra en su sector. En el interior superior, los cinco refuerzos se activan juntos al terminar los ocho iniciales y llegar a x=23. El coordinador de la última oleada se activa con sus combatientes. La puerta o escalera de cada escena permanece cerrada hasta contabilizar todas sus derrotas.

Las cinco intervenciones conservan su secuencia. El aviso de los pistoleros usa un umbral que se alcanza avanzando desde la derecha. Coby se instancia con su prefab existente en los cuatro interiores. La arena conserva terreno, combate, 750 HP, dos fases, remate con Bazooka y presentación del jefe. La partida conserva HP, vidas, PE y desbloqueos entre escenas.

## Validación

La sonda D3D11 de geometría pasó **1/1** desde Jugar. Recorrió los pisos continuos, subió las tres escaleras caminando, pasó por la puerta hacia la izquierda, activó la oleada al cruzar x=23 y confirmó las cuatro transiciones con E. El mismo estado y progreso llegaron a la arena. La sonda aisló la geometría con derrotas de prueba. La victoria de campaña por combate normal se mide por separado. [Registro de entradas y accesos](../Logs/LEVEL-012B/views-linked/recorrido-teclado.txt) · [Resultado XML](../Logs/LEVEL-012B/views-linked/Journey.xml)

Coby siguió a Luffy en ambas direcciones y saltó hasta el descanso izquierdo en la prueba enlazada. El seguimiento vertical fue intermitente. En esa prueba se quedó al pie de las dos escaleras derechas, aunque en otras ejecuciones el salto derecho fue aceptado. Conserva su IA y aparece en la zona siguiente junto al recorrido. [Seguimiento enlazado](../Logs/LEVEL-012B/views-linked/recorrido-teclado.txt) · [Muestra de variación](../Logs/LEVEL-012B/views-delivery/recorrido-teclado.txt)

El mejor intento inicial con combate y teclado normales completó la bodega con 62,1 HP y dos vidas y derrotó a 1/8 enemigos en la habitación derecha antes de Game Over. En ese tramo se superpusieron ataques de espadachín y corpulento al avanzar con poca energía tras la transición. Un primer intento perdió las tres vidas ante el primer pistolero de la bodega tras agotar la guardia. Una estrategia de guardia más breve ante las balas permitió superar ese tramo. No se tocaron estadísticas, daño, hitboxes, IA de Coby ni animaciones. [Primer intento](../Logs/LEVEL-012B/victory/zonas.tsv) · [Segundo intento](../Logs/LEVEL-012B/views-final/zonas.tsv) · [Repetición](../Logs/LEVEL-012B/victory-2/zonas.tsv)

El último intento descansó entre tramos hasta recuperar energía de forma natural. Derrotó a los ocho enemigos de la bodega y entró en la segunda zona con 55,1 HP, dos vidas y 96,4 PE. Derrotó a 2/8 en la habitación derecha antes de agotar las vidas. Volvieron a coincidir espadachines, corpulentos y fuego a distancia durante los retrocesos. El recorrido completo de 37 enemigos y Alvida **queda sin confirmar mediante combate normal**. [Último recorrido de combate](../Logs/LEVEL-012B/victory-refined/recorrido-teclado.txt) · [Telemetría](../Logs/LEVEL-012B/victory-refined/zonas.tsv)

Otra ejecución enlazada confirmó con F las cinco conversaciones y comprobó que todos sus identificadores quedaron registrados en la misma partida. Las pruebas focalizadas de accesos pasaron 3/3, incluido cierre con Bazooka y reinicios. [Diálogos y transiciones](../Logs/LEVEL-012B/views-dialogos/recorrido-teclado.txt) · [Resultado de accesos y cierre](../Logs/LEVEL-012B/test-accesos/Resultado.xml)
Suites completas ejecutadas sobre las escenas finales.

- EditMode **164/164**. [Resultado](../Logs/LEVEL-012B/tests-delivery/EditMode.xml)
- PlayMode sin gráficos **171/171**. [Resultado](../Logs/LEVEL-012B/tests-delivery/PlayMode.xml)
- PlayMode D3D11 **171/171**. [Resultado](../Logs/LEVEL-012B/tests-delivery/PlayMode-D3D11.xml)

Capturas D3D11 del [acceso de bodega](../Logs/LEVEL-012B/views-linked/acceso-PrototypeMovement.png), [puerta de la habitación derecha](../Logs/LEVEL-012B/views-linked/acceso-PrototypeForwardDeck.png), [escalera izquierda](../Logs/LEVEL-012B/views-linked/acceso-PrototypeCargoDeck.png), [oleada superior](../Logs/LEVEL-012B/views-linked/oleada-final.png) y [entrada a cubierta](../Logs/LEVEL-012B/views-linked/entrada-AlvidaArena.png).

## Candidata y seguridad

La candidata Windows x64 quedó en `Builds/LEVEL-012B-RC-20261213-061722/One Piece 2D.exe`. Unity terminó con código 0. Se verificaron el encabezado PE x64, las seis escenas y los hashes de los 15 archivos funcionales modificados usados al compilar. La ejecución de combate se evaluó en PlayMode. [Ejecutable](../Builds/LEVEL-012B-RC-20261213-061722/One%20Piece%202D.exe) · [Comprobación](../Logs/LEVEL-012B/Windows-verificacion.txt) · [Registro](../Logs/LEVEL-012B/Windows-build-final.log)

Se preservaron `AlvidaCombatPreview.unity`, `organizationId`, el stash de Coby y las candidatas de LEVEL-012, LEVEL-012A y LEVEL-012A.1. Rama y HEAD siguen en la base indicada, sin commit, push, merge ni rebase. [Git y archivos protegidos](../Logs/LEVEL-012B/git-final.txt) · [Manifiesto SHA-256](../Logs/LEVEL-012B/SHA256.txt)

Manifiesto y evidencias locales en [Logs/LEVEL-012B](../Logs/LEVEL-012B/). Las imágenes y registros de la sonda de geometría corresponden a una prueba separada del recorrido de combate. En esa sonda se resuelven las derrotas por prueba para aislar los accesos y el seguimiento.
