# LEVEL-012A — Estructura del barco y enemigos

Unity 6000.6.7f1 · Rama `feature/alvida-boss` · Base GIT-030 `199b1d130490f76442219d42d29fccdbe42e0bf1`. Ajustes en respuesta a la validación manual de la candidata LEVEL-012.

## Encuentros de campaña

| Zona | Espadachines | Corpulentos | Pistoleros | Orden |
| --- | ---: | ---: | ---: | --- |
| Interior inicial | 3 | 2 | 0 | Primera oleada de tres espadachines, seguida de dos corpulentos de uno en uno. |
| Proa | 3 | 2 | 1 | Pistolero, espadachín, corpulento, espadachín, corpulento, espadachín. |
| Bodegas | 3 | 2 | 1 | Pistolero y cinco relevos alternados entre espada y corpulento. |
| Popa | 4 | 2 | 2 | Pistolero, espadachín, corpulento, espadachín, pistolero, corpulento y dos espadachines consecutivos. |
| **Total** | **13** | **8** | **4** | **25 enemigos obligatorios.** |

En el inicio se conserva el entrenamiento y la oleada original, incluido su registro y su ficha única. Retiré el pistolero opcional de la cubierta inicial, con el poste de práctica aún disponible para F6/F7/F8. Los enemigos nuevos son instancias de los prefabs existentes. Los refuerzos entran tres segundos después de asentarse la derrota del grupo anterior. Los dos corpulentos del inicio salen en el pasillo de entrenamiento, al otro lado de la abertura respecto de la primera oleada. La salida con E exige derrotar a todos los obligatorios de esa zona y muestra el progreso. El registro pertenece a la sesión de partida, así que perder una vida no duplica derrotas ni la ficha. Al perder una vida, el superviviente activo vuelve a su punto de inicio con el HP que le quedaba. Los identificadores históricos de proa, bodegas y popa se conservan como claves de objetivo.

El grupo inicial mantiene su coordinación de ataques. Los demás refuerzos se activan de uno en uno. Popa tiene la secuencia más larga y alterna disparos y combate cuerpo a cuerpo. No se añadieron vida, energía, carne, joyas ni bombas. Los prefabs, perfiles de ataque y controles mantienen sus estadísticas y reglas.

## Arte y audio

El recorrido previo a la arena usa fondos interiores pixel art alineados con la geometría existente. La entrada conserva el entrenamiento, a Coby y el hueco, que ahora se lee como una abertura interior. Proa añade vigas, puertas y portillos pequeños. Bodegas reutiliza el lenguaje visual de la carga, con faroles y mayor densidad de barriles y cajas. Popa termina en una escalera visual junto al paso E.

La arena abre el recorrido al cielo y al mar, con dos tramos de tablones, barandillas, mástiles, vela, cabos y utilería. Se conservaron los dos pisos de combate, el hueco, las posiciones de aparición y la cámara. El fondo de la arena y los fondos interiores son capas visuales. El arte exterior anterior sigue disponible para el menú principal.

Se conservan las cinco conversaciones, F y E. El controlador de audio existente mantiene Adventure durante las cubiertas, usa el ambiente Cargo en los cuatro interiores y OpenDeck con el tema Boss en la arena. Los nuevos piratas reutilizan los sonidos de sus componentes.

## Alvida

En la arena se aplica una corrección de presentación a una única silueta. Walk baja un píxel su pivote, Sweep 01–04 lo baja dos para alinear la línea de apoyo, Smash usa 196 PPU de presentación frente a 206 originales para aumentar uniformemente alrededor de un 5 %, junto con un ajuste horizontal de 14 px, e Impact corrige 12 px en horizontal. Se preservan los archivos de arte de origen, su importación y la cadencia de los clips. El cambio de escala de Smash es uniforme. No se aplicó transparencia ni se alteraron hitboxes, eventos, daños o controles. Idle, Hit, Stagger y Defeat mantienen sus poses de origen.

Las comparaciones se grabaron en la arena a velocidad normal con el mismo fondo, cámara y ataques, desactivando solo la corrección visual para la toma de referencia. En cada GIF, izquierda antes y derecha después. [Atlas de origen](../Logs/LEVEL-012A/Alvida-antes.png) · [Sweep](../Logs/LEVEL-012A/alvida-comparison/Comparativa-Sweep.gif) · [Smash](../Logs/LEVEL-012A/alvida-comparison/Comparativa-Smash.gif) · [Impact](../Logs/LEVEL-012A/alvida-comparison/Comparativa-Impact.gif) · [Tiempos y pivotes](../Logs/LEVEL-012A/alvida-comparison/recorrido-teclado.txt)

Persisten diferencias del dibujo original, visibles sobre todo en Smash 01, 02 y 08, e Impact 01 y 06, al cambiar de o volver a Idle. Para una continuidad completa habría que redibujar la cabeza y el torso, el cinturón y el agarre de la maza en esos empalmes. Hit 01 y 04 y Stagger 01 y 05 también conservan diferencias de cabeza, ropa y arma entre extremos de secuencia y reposo. El aspecto de un solo puño en Gatling y el tiempo de reacción de los enemigos quedan para evaluación posterior. Esta versión conserva su animación, hitstun, resistencia al aturdimiento y ventanas de contraataque. La caída y `Defeat_08` se conservan. Alvida mantiene 750 HP, dos fases y el estado Vulnerable de 1 HP con remate obligatorio de Bazooka.

## Jugabilidad y validación

Se recuperó el montaje de cinco escenas, la distribución de 25 enemigos, el ajuste visual de Alvida, la candidata Windows x64 y la totalidad de las suites. Los 23 archivos Unity cambiados coinciden por SHA-256 con las dos copias de validación. La comprobación de geometría verificó las propiedades físicas y de cámara de los objetos conservados. [Geometría](../Logs/LEVEL-012A/geometria.txt)

| Validación | Resultado |
| --- | --- |
| EditMode completo, incluidas las cuatro verificaciones de reparto | [164/164](../Logs/LEVEL-012A/tests/EditMode.xml) |
| PlayMode completo sin gráficos | [171/171](../Logs/LEVEL-012A/tests/PlayMode.xml) |
| PlayMode completo con D3D11 | [171/171](../Logs/LEVEL-012A/tests/PlayMode-D3D11.xml) |
| Game Over por combate y reinicio con R por teclado | [1/1](../Logs/LEVEL-012A/negative/Journey.xml) |
| Grabación comparativa de Alvida a velocidad normal | [1/1](../Logs/LEVEL-012A/alvida-comparison/Journey.xml) |
| Cierre de la candidata de Windows | [Código 0](../Logs/LEVEL-012A/windows/salida.txt) |

La prueba de integración `AllObjectivesOpenOneWayExitsAndArenaRestartStartsAFreshRun` comprobó que el primer grupo por sí solo no abre la entrada siguiente, que se contabilizan todos los obligatorios de cada zona, las cuatro salidas activadas por E, la persistencia de HP, vidas, energía, especiales y progreso, y la limpieza de la partida tras Enter. Para aislar estos contratos, esa prueba aplica derrotas mediante la API de combate. Las suites también verificaron el seguimiento de Coby, la conservación del audio y la compatibilidad de los menús, pausa y configuración.

La sonda narrativa aprobó las cinco conversaciones con F, las cuatro salidas con E y la llegada a Alvida con sus 750 HP. Usó derrotas de prueba para aislar la narrativa y el avance. Las suites verificaron las dos fases y el remate válido con Bazooka. [Integración narrativa](../Logs/LEVEL-012A/integracion-narrativa/Journey.xml) · [Inicial](../Logs/LEVEL-012A/integracion-narrativa/01-inicio.png) · [Proa](../Logs/LEVEL-012A/integracion-narrativa/05-llegada-segundo.png) · [Bodegas](../Logs/LEVEL-012A/integracion-narrativa/09-llegada-bodegas.png) · [Popa](../Logs/LEVEL-012A/integracion-narrativa/13-llegada-popa.png) · [Arena](../Logs/LEVEL-012A/integracion-narrativa/16-carga-arena.png)

**Balance pendiente.** La ruta con teclado y daño normal derrotó a los cinco enemigos del inicio y llegó a proa con 73 HP y una vida. Derrotó al pistolero y al primer espadachín. Con 2 de 6 derrotas registradas, el primer corpulento agotó la última vida pese a que quedaba energía. Esto confirma un riesgo de dificultad acumulada y deja pendiente una victoria completa con controles normales. Para evaluar el próximo ajuste, comparar una partida manual y revisar qué refuerzos deben bloquear cada salida. [Registro con teclado](../Logs/LEVEL-012A/victory/recorrido-teclado.txt) · [Resultado](../Logs/LEVEL-012A/victory/Journey.xml)

## Candidata y Git

La candidata Windows x64 arranca sin Unity y mantiene las seis escenas del build. Salir devolvió código 0. Conserva la carpeta completa al copiarla.

- Ejecutable `C:\Proyectos\OnePiece2D\one piece\Builds\LEVEL-012A-RC-20261212-133750\One Piece 2D.exe`
- Carpeta `C:\Proyectos\OnePiece2D\one piece\Builds\LEVEL-012A-RC-20261212-133750`

[Inventario](../Logs/LEVEL-012A/candidata-inventario.txt) · [Compilación](../Logs/LEVEL-012A/Windows-build-candidata.log) · [Salida](../Logs/LEVEL-012A/windows/salida.txt)

Trabajo local sobre GIT-030. Se preservaron la candidata de LEVEL-012, la modificación previa de `AlvidaCombatPreview.unity`, `organizationId` y el stash de Coby `94cc8cd`. Sin commit ni push. [Evidencias y manifiesto](../Logs/LEVEL-012A/SHA256.txt)
