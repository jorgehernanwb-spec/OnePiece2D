# LEVEL-012 — Validación final y versión candidata para entrega

Unity 6000.6.7f1 · `feature/alvida-boss` · GIT-030 `199b1d130490f76442219d42d29fccdbe42e0bf1`. Candidata para la entrega del lunes 14 de diciembre de 2026, pendiente de revisión manual del usuario.

## Auditoría del alcance

Se revisaron los informes LEVEL-001 a LEVEL-011, la lista de escenas habilitadas, las referencias de escena y el flujo de partida. LEVEL-001 propuso siete **roles** de recorrido que podían agruparse. El build actual usa cuatro cubiertas, una arena que contiene el cierre y el menú como entrada. [Auditoría original](LEVEL-001.md) · [Diseño de cubiertas](LEVEL-008.md) · [Menús](LEVEL-011.md)

| Requisito | Estado | Integración real y límites |
| --- | --- | --- |
| Movimiento, salto y agachado | Implementado | Jugador en las cinco escenas jugables. Cruce real del hueco inicial y caída con recuperación de posición. |
| Puños, patadas y combos | Implementado | J y K, variantes por postura y secuencias de combate. Presentes en campaña y cubiertos por PlayMode. |
| Defensa y resistencia | Implementado | Shift, guardia frontal, coste, ruptura, recuperación y reflejo de proyectiles. El HUD muestra barras y estado. |
| Tutorial de controles | Parcial | Menú de controles, Coby, blanco y tirador de práctica en la cubierta inicial. F6/F7/F8 disparan pruebas de defensa. La salida se abre con la oleada y el tutorial no valida cada acción por separado. |
| Pistol, Gatling, Bazooka y progresión | Implementado | L → I → U según el primer uso efectivo. PE regenerativo y cooldowns. La sesión conserva esta progresión entre cubiertas. |
| Espadachines | Implementado | Tres actores activos en la cubierta central. Su derrota abre la primera salida. |
| Pistoleros | Implementado | Un pistolero opcional detrás del punto inicial y uno requerido en cada una de las otras tres cubiertas. Los tres requeridos abren las salidas correspondientes. |
| Pirata corpulento y encuentro mixto | Parcial | Corpulento activo en la cubierta inicial, zona lejana sobre X 28. La primera salida está cerca de X 12,2 y el recorrido obligatorio puede omitirlo. Su derrota no integra un objetivo mixto de avance. |
| Barriles y cajas | Parcial | Utilería visible, incluida la carga de bodegas. Los rompibles con contenido funcional siguen pendientes. |
| Carne, joyas y bombas | Pendiente | Sin carne que cure, joyas que recarguen PE ni bombas de daño ambiental jugables. La ficha funcional registra la recogida y no concede HP ni PE. |
| Recuperación y persistencia de partida | Parcial | Perder una vida restaura HP y defensa. Caer devuelve al inicio del tramo con el estado vivo. El traspaso conserva sesión, HP, defensa y objetivos. El guardado entre ejecuciones se limita a preferencias de audio. |
| Coby y cinco intervenciones | Implementado | Seguimiento y reacción en la primera cubierta, Coby visible en la arena, cinco conversaciones de campaña y frase final. F y avance automático. |
| Cuatro cubiertas y arena | Implementado | Cinco escenas jugables conectadas por cuatro salidas con E. Cámara, límites y puntos de entrada propios. |
| Alvida, Bazooka final y victoria | Implementado | Dos fases, estado Vulnerable a 1 HP, remate con Bazooka, `Defeated`, `Defeat_08`, diálogo y pantalla final. |
| Música y efectos | Implementado | Tema de aventura en menú y cubiertas, ambiente exterior e interior, tema de Alvida y efectos de movimiento, combate, especiales e interfaz. |
| Menú, pausa y ajustes | Implementado | Jugar, Controles, Configuración y Salir. Pausa, reanudación, reinicio y retorno. Preferencias persistentes. |
| Game Over y reinicios | Implementado | R después de Game Over, Enter después de victoria y reinicio limpio desde pausa. |

El encuentro mixto, la curación en combate y los objetos funcionales constituyen las brechas principales respecto del alcance original. Se mantienen como pendientes con impacto de alcance. No se añadieron ni se reajustaron durante esta auditoría.

## Jugabilidad y dificultad

La sonda de teclado completó desde Jugar las cinco escenas de campaña, cuatro transiciones con E, cinco conversaciones, los tres especiales, victoria y reinicio con Enter. El recorrido tomó **131,53 segundos de reloj de juego** desde la cubierta inicial hasta el reinicio, cerca de 2 min 12 s con una ruta conocida. Gran parte del recorrido se ejecutó con reloj de simulación fijo y el cierre a velocidad normal. Esta cifra es una referencia de ruta automatizada, sin tiempo de aprendizaje ni exploración opcional. La segunda línea de Coby y la frase de victoria duraron **3,20 s** en lecturas a velocidad normal. [Victoria](../Logs/LEVEL-012/victory/recorrido-teclado.txt) · [Lectura](../Logs/LEVEL-012/readability/recorrido-teclado.txt)

El primer hueco de 1,2 unidades fue alcanzable con D y Espacio. La oleada inicial terminó con 28 HP y dos vidas. El recorrido llegó a bodegas con 9 HP, salió con 2 HP y llegó a Alvida con 88 HP y una vida tras perder una vida en popa. La arena registró las dos fases, once lanzamientos de desgaste con Bazooka, un lanzamiento fallido en Vulnerable y un remate válido. El final dejó a Luffy con 72 HP y una vida. El inventario en ejecución confirmó tres espadachines, un pistolero, un corpulento en X 28 y Coby en la primera cubierta. [Inventario de actores](../Logs/LEVEL-012/victory/inventario.tsv)

Los tramos de proa, bodegas y popa usan un duelo de pistolero como condición de avance. El inicio concentra el salto y la oleada de tres, con menos margen para equivocarse que los duelos posteriores. El HUD muestra el próximo especial y el PE. El jugador que llegue con poca vida depende de evitar daño, usar guardia o recuperar salud al perder una vida. En Alvida, un Bazooka que falla deja al jefe vulnerable y permite reintentar. El riesgo observado es de legibilidad y dificultad, especialmente para una primera partida. La prueba automatizada confirma una ruta viable y no mide cuántos intentos necesitará un jugador nuevo.

Para una iteración con autorización de diseño, conviene evaluar con jugadores nuevos la lectura del primer hueco y de la salida, la dificultad de la oleada inicial y si se entiende la secuencia L → I → U. La progresión del corpulento y las recompensas pendientes requieren decisión de alcance.

## Revisión visual y de audio

Se revisó el menú de la candidata y su configuración en 16:9 y 4:3, con un arranque adicional a 1280 × 720 para verificar Jugar con ratón, HUD y Coby. Las cuatro cubiertas tienen elementos y colores diferenciados. Los fotogramas de recorrido permiten revisar saltos, lectura de diálogos, enemigos y encuadre al cambiar de escena. La prueba de especiales a velocidad normal usa su banco explícito y se complementa con el uso de especiales en campaña. El solapamiento menor de Bazooka se conservó. La arena mantiene arte más austero que las cuatro cubiertas. El panel de victoria y el de Game Over se leyeron correctamente. Para capturar el HUD real de Game Over, una sonda visual de Windows indujo tres derrotas en la cubierta inicial. La ruta negativa independiente agotó las vidas usando los controles normales. [Victoria](../Logs/LEVEL-012/victory/27-fin-del-nivel.png) · [Game Over con HUD](../Logs/LEVEL-012/diagnostico/gameover-visual/game-over-hud.png) · [Pausa](../Logs/LEVEL-012/diagnostico/sesiones/02-pausa.png) [Capturas Windows](../Logs/LEVEL-012/windows/) · [Especiales a velocidad normal](../Logs/LEVEL-012/normal-specials/)

La mezcla de Unity se capturó digitalmente en 18 fragmentos a 48 kHz. El mayor pico fue **−12,29 dBFS**, con **0 muestras al 99,9 % de escala completa**. Los fragmentos cubren menú, cubiertas y arena. La traza de eventos registra ataques, especiales, victoria y Game Over. Las muestras son acotadas al tiempo real de la sonda y no certifican todos los picos de una partida humana. En la candidata se comprobó que el silencio sobrevive al cierre y reapertura, y se restauró su estado inicial. La escucha personal con audífonos y parlantes permanece pendiente. [Niveles](../Logs/LEVEL-012/audio-niveles.tsv) · [Eventos de victoria](../Logs/LEVEL-012/victory/cues.txt) · [Eventos de Game Over](../Logs/LEVEL-012/negative/cues.txt) · [Silencio tras reapertura](../Logs/LEVEL-012/windows/960x540-silencio-persistente.png)

## Estabilidad y rendimiento

Equipo de prueba con Windows 11, AMD Ryzen 5 7535HS, RTX 2050, 23.882 MiB de RAM y D3D11 en los recorridos. Se midieron intervalos reales con reloj monotónico, incluyendo la sobrecarga de la sonda y las capturas. Los valores de PlayMode son comparativos y el ritmo de simulación de la ruta se controló deliberadamente.

| Medición | Resultado |
| --- | --- |
| Campaña de victoria en PlayMode, D3D11 | P95 de 0,77 ms entre fotogramas consecutivos de una escena. Gatling activo 1,65 ms y Bazooka activo 0,82 ms. Se registraron 12 intervalos mayores de 33,33 ms. |
| Banco de especiales a velocidad normal, D3D11 | P95 de 0,32 ms en Gatling y 0,39 ms en Bazooka. Se observaron dos intervalos mayores de 33,33 ms durante la prueba completa. |
| Tecla E hasta `sceneLoaded`, cuatro transiciones | 63,1, 37,8, 44,4 y 208,2 ms reales en la ruta de victoria. La última es la entrada a la arena. |
| Windows de diagnóstico, D3D11, 1280 × 720 | 565 intervalos en cuatro ciclos de partida, pausa, reanudación, reinicio y retorno. Mediana 6,96 ms, P95 8,89 ms, P99 16,10 ms. Cinco intervalos superaron 33,33 ms contando cargas y capturas. |
| Memoria asignada por Unity en esos cuatro ciclos de Windows | 255,25 MiB en la primera partida y 258,62 MiB al último retorno. La memoria reservada permaneció en 537,09 MiB. La ventana corta permite detectar cambios gruesos entre reinicios. |

[Medición de fotogramas](../Logs/LEVEL-012/frame-resumen.tsv) · [Tiempos de carga](../Logs/LEVEL-012/victory/cargas.tsv) · [Memoria de PlayMode](../Logs/LEVEL-012/memoria-recorrido.tsv) · [Reinicios Windows](../Logs/LEVEL-012/diagnostico/sesiones/sesiones.csv) · [Intervalos Windows](../Logs/LEVEL-012/diagnostico/sesiones/frame-ms.txt)

### Incidencias

| Incidencia | Gravedad y estado |
| --- | --- |
| `ComputeBuffer` al salir | Baja. Se reprodujo en D3D11 y D3D12 al cerrar desde el menú. La sonda A/B encontró activo al salir el búfer estático `GpuDeformationSystem.s_FallbackBuffer` de Unity 2D Animation, con 64 elementos de 64 bytes. Invocar solo `ClearFallbackBuffer` en el ejecutable de diagnóstico eliminó el aviso y ambos procesos salieron con código 0. Es una limpieza tardía del búfer de respaldo del paquete en el cierre. La prueba y la memoria reservada estable durante los reinicios no mostraron acumulación observable. La candidata conserva el paquete y su ciclo de vida original. |
| Aviso URP de Bloom | Bajo. Se reproduce en la candidata con ambos backends. El shader de Bloom figura como no compatible o excluido del build. Menú, HUD, actores y diálogos se renderizaron sin un defecto visual grave observado. La configuración se conserva. |
| Timestamp de presentación DXGI en una corrida D3D11 | Bajo. Unity registró el cambio a muestreo de CPU hasta mover la ventana. Las métricas de la sonda se tomaron por reloj monotónico. |
| Comprensión de la ruta inicial y dificultad | Media, pendiente de jugador nuevo. El entrenamiento es opcional, el primer tramo exige salto y oleada, y la ruta llegó a 2 HP. |
| Encuentro mixto y objetos funcionales | Brecha de alcance. El corpulento se puede omitir y carne, joyas, bombas y rompibles siguen pendientes. |

[ComputeBuffer sin intervención](../Logs/LEVEL-012/diagnostico/buffer-baseline/Player.log) · [Liberación aislada](../Logs/LEVEL-012/diagnostico/buffer-release/Player.log) · [Registro candidato D3D11](../Logs/LEVEL-012/windows/candidata-1280x720.log) · [Registro candidato D3D12](../Logs/LEVEL-012/windows/D3D12-960x540.log)

Los registros de las suites finales, los recorridos y la candidata no mostraron excepciones críticas ni errores de referencias faltantes en las ejecuciones descritas. No se efectuaron correcciones de producción. Se reintentó el primer arranque de la sonda de victoria después de que Unity liberara el proyecto temporal.

## Pruebas finales

| Validación | Resultado |
| --- | --- |
| EditMode completo | [160/160](../Logs/LEVEL-012/tests/EditMode.xml) |
| PlayMode sin gráficos | [171/171](../Logs/LEVEL-012/tests/PlayMode.xml) |
| PlayMode D3D11 | [171/171](../Logs/LEVEL-012/tests/PlayMode-D3D11.xml) |
| Menú a victoria y Enter | [1/1](../Logs/LEVEL-012/victory/Journey.xml) |
| Game Over desde el recorrido y R | [1/1](../Logs/LEVEL-012/negative/Journey.xml) |
| Lectura automática y banco de especiales | [2/2](../Logs/LEVEL-012/readability/Journey.xml) · [Especiales](../Logs/LEVEL-012/normal-specials/Journey.xml) |
| Pausa, reinicio, regreso y segunda partida | [Cuatro ciclos en Windows de diagnóstico](../Logs/LEVEL-012/diagnostico/sesiones/sesiones.csv) |
| Persistencia, Salir y código de salida | [Silencio persistente en la candidata](../Logs/LEVEL-012/windows/960x540-silencio-persistente.png) · [Código 0 en D3D11 y D3D12](../Logs/LEVEL-012/windows/cierre.txt) |

La prueba de teclado desde la herramienta de escritorio no reprodujo Escape en la candidata. La pausa se validó con entrada de Input System en PlayMode y en el ejecutable de diagnóstico. La comprobación con teclado físico queda en la revisión manual.

Se compararon 1.561 rutas versionadas de Unity por copia. La copia del build y de EditMode/PlayMode sin gráficos coincidió íntegramente. En la copia D3D11, la única diferencia fue la lista serializada `m_RuntimeSettings` de URP en las cachés de trabajo de Unity. El archivo de la rama se preservó. [Identidad de las copias](../Logs/LEVEL-012/identidad-copias.txt)

## Candidata Windows x64

**Ejecutable:** `C:\Proyectos\OnePiece2D\one piece\Builds\LEVEL-012-RC-20261212-123316\One Piece 2D.exe`

**Carpeta completa:** `C:\Proyectos\OnePiece2D\one piece\Builds\LEVEL-012-RC-20261212-123316`

La compilación Windows x64 de Unity contiene 216 archivos y ocupa 414.497.313 bytes. Se comprobaron las seis escenas, desde el menú hasta la arena, y los archivos empaquetados de recursos. Se puede iniciar sin Unity. Conserva la carpeta completa al moverla. El respaldo de depuración que generó Unity quedó en la carpeta hermana con sufijo `-UnityDebug`. [Inventario del build](../Logs/LEVEL-012/candidata-inventario.txt) · [Registro de compilación](../Logs/LEVEL-012/Windows-build.log)

### Revisión manual pendiente

1. Abre el ejecutable con su carpeta completa. Revisa Menú, Controles, HUD, diálogos y pausa en tu resolución. Confirma Escape y la reanudación con el teclado físico.
2. Recorre la cubierta inicial con A/D, Espacio y C o S. Practica J/K y Shift. Cruza el hueco, supera la oleada y usa E cuando la salida se vea verde. Comprueba que entiendes L → I → U y qué ocurre al quedarte sin PE.
3. Juega hasta Alvida. Prueba un Bazooka fallido y un remate válido. Comprueba victoria y Enter. En otra partida, verifica Game Over y R. Usa también Reiniciar partida, Volver al menú, Jugar de nuevo y Salir.
4. Con audífonos y luego con parlantes, compara música del menú, cubierta inicial, bodegas y arena. Escucha pasos, guardia, golpes, especiales, victoria y Game Over. Ajusta cada volumen, activa silencio, cierra y reabre. Comprueba si se tapan efectos importantes o si oyes distorsión, saltos o chasquidos. Devuelve los ajustes a tu preferencia.
5. Anota resolución, minutos hasta Alvida, vidas restantes, saltos o salidas confusas, y cualquier tirón repetible. Guarda una captura si encuentras un problema.

## Archivos y Git

Se añadió este informe. Las sondas temporales, XML, capturas, registros y manifiestos se guardan en [Logs/LEVEL-012](../Logs/LEVEL-012/). La candidata está en una carpeta nueva de `Builds`. Se preservaron `AlvidaCombatPreview.unity`, `organizationId` y el stash de Coby `94cc8cd59a06e760290b0b2187db73a40a92f0a8`. La rama conserva el HEAD de GIT-030. [Manifiesto SHA-256](../Logs/LEVEL-012/SHA256.txt)
