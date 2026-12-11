# LEVEL-007 — Diálogos e interacciones del barco de Alvida

| ID de partida | Tramo y disparador | Texto |
| --- | --- | --- |
| `coby-intro` | `PrototypeMovement`, al entrar | **Coby:** «Soy Coby. Alvida no me deja marchar.» **Luffy:** «¡Pues vámonos, Coby! Yo abro camino.» |
| `swordsmen-warning` | `PrototypeMovement`, desde X 6,1, cerca del primer hueco | **Espadachín:** «¡Alto! Nadie cruza nuestra cubierta.» |
| `coby-reaction` | `PrototypeMovement`, desde X 6,1 tras registrar la derrota de los tres espadachines | **Coby:** «¡Los tres se rindieron! Voy detrás de ti.» **Luffy:** «¡Vamos! Todavía queda barco.» |
| `gunner-warning` | `PrototypeForwardDeck`, desde X 3,2 | **Pistolero:** «¡Otro paso y te las verás conmigo!» |
| `alvida-intro` | `AlvidaArena`, al entrar | **Alvida:** «¡En mi barco, nadie me desafía!» **Luffy:** «Entonces te toca conocerme.» |

Bodegas y popa conservan sus encuentros actuales. Los textos son breves y se editan desde la lista serializada del componente de escena. La frase del cierre posterior a la victoria sigue en `AlvidaLevelEnding`.

## Activación y controles

`DeckStory` evalúa las condiciones de posición y oleada durante la partida, selecciona una intervención a la vez y reutiliza `StoryPanel` para mostrar el hablante y la línea. Se presenta en la zona superior central para dejar libre el área de juego y reservar la ubicación inferior al cierre de victoria. El ancho se adapta al encuadre de la cámara. **F** avanza una línea o cierra la última. Una pulsación mantenida cuenta una sola vez. Si el jugador sigue jugando, cada línea se lee durante 3,2 segundos y avanza automáticamente.

La presentación es no bloqueante. Durante la introducción de Alvida el jugador puede combatir o defenderse desde el primer momento. E sigue controlando las salidas, R reinicia en Game Over y Enter reinicia desde la victoria. La presentación de la arena se oculta cuando Alvida pasa a Defeated. El cierre espera la pose final según LEVEL-006.

## Persistencia

`RunProgress` conserva los IDs completados junto al resto de datos de partida. Un cambio de escena preserva esos registros. Durante la secuencia de pérdida de vida se oculta el panel. Si una línea quedó pendiente en el tramo activo, vuelve a mostrarse al recuperar el control. Las conversaciones completadas no se repiten al reaparecer. Game Over con R y victoria con Enter crean una partida nueva y permiten volver a hablar.

Coby y los piratas son los ya presentes en las escenas. La reacción de Coby usa la oleada registrada y no depende de alcanzarlo físicamente. La configuración se mantiene en un componente del jugador y no modifica IA, colliders, estadísticas, objetivos de salida ni fases.

## Validación

Unity 6000.6.7f1. Las referencias de LEVEL-006 fueron 156/156 EditMode, 163/163 PlayMode y 1/1 en cada ruta gráfica. La evidencia de LEVEL-007 se guarda en `Logs/LEVEL-007/`.

Las ejecuciones nuevas aprobaron **156/156 EditMode** y **164/164 PlayMode**. La prueba añadida verifica F, el bloqueo de avances repetidos por pulsación sostenida, la convivencia con E y movimiento, el cierre del diálogo y la persistencia tras caer. También pasaron las pruebas de cierre y reinicio, Coby, enemigos y especiales. [EditMode](../Logs/LEVEL-007/EditMode.xml) · [PlayMode](../Logs/LEVEL-007/PlayMode.xml)

La primera sonda detectó que una pulsación de F podía avanzar dos veces al leer `wasPressedThisFrame` desde la presentación. La implementación final consume una vez cada evento de una `InputAction` de botón. La revisión del aviso de cubierta detectó que su primera línea podía heredar el plazo anterior y quedar oculta. Al seleccionar una intervención se reinicia el plazo y la prueba automatizada exige que el primer panel del aviso esté visible.

La ruta de victoria aprobó **1/1**. Simuló teclado mediante Input System desde `PrototypeMovement`, completó las cinco intervenciones, abrió las cuatro salidas y llegó al jefe con 88 HP, una vida y 20,0 PE. Observó un Bazooka fallido en Vulnerable, un único `Defeated` por un impacto válido, `Defeat_08` y el cierre del nivel. Enter limpió el registro de la partida. La ruta de Game Over aprobó **1/1**, reapareció tras caer en la arena y reinició con R. [XML de victoria](../Logs/LEVEL-007/victory.xml) · [Registro de victoria](../Logs/LEVEL-007/victory/recorrido-teclado.txt) · [XML de Game Over](../Logs/LEVEL-007/negative.xml)

En una prueba gráfica adicional se quitó la cadencia artificial de captura para comprobar el avance automático. La segunda línea de la introducción se mantuvo visible durante **3,20 s reales**. [XML de lectura](../Logs/LEVEL-007/readability.xml) · [Registro](../Logs/LEVEL-007/readability/recorrido-teclado.txt)

Capturas del render de cámara en PlayMode. [Presentación de Coby](../Logs/LEVEL-007/victory/N1-coby.png) · [Aviso del espadachín](../Logs/LEVEL-007/victory/N2-espadachin.png) · [Reacción de Coby](../Logs/LEVEL-007/victory/N3-coby-reaccion.png) · [Pistolero](../Logs/LEVEL-007/victory/N4-pistolero.png) · [Alvida](../Logs/LEVEL-007/victory/N5-alvida.png) · [Combate activo](../Logs/LEVEL-007/victory/19-inicio-combate.png) · [Victoria](../Logs/LEVEL-007/victory/24-defeated.png) · [Cierre](../Logs/LEVEL-007/victory/27-fin-del-nivel.png) · [Reinicio](../Logs/LEVEL-007/victory/29-reinicio.png)

## Archivos y pendientes

- `PrototypeMovement.unity`, `PrototypeForwardDeck.unity` y `AlvidaArena.unity` contienen los textos y disparadores.
- `DeckStory.cs` y su metadato coordinan la presentación. `StoryPanel.cs` añade ocultación y ubicación configurable.
- `RunProgress.cs` registra IDs completados. `DeckTransitionTests.cs` cubre F, convivencia con E y movimiento, reaparición y limpieza.

Siguen pendientes el arte y la geometría definitivos, las superposiciones de personajes, el evento sin función de `AlvidaIdlePreview` y el pulido menor de Gatling y Bazooka.

Trabajo local en `feature/alvida-boss` sobre `388c5d441714ba2ef5ecd4c375a1b40075255291`. Se conserva el stash de Coby `94cc8cd` y la configuración de `organizationId`.
