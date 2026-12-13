# LEVEL-012B — Reestructuración definitiva del barco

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
