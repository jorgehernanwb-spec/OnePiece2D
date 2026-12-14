# LEVEL-006 — Cierre narrativo del barco de Alvida

## Secuencia

`AlvidaLevelEnding` escucha `AlvidaBoss.Defeated` en `AlvidaArena`. El jefe emite el evento cuando un Bazooka conecta en Vulnerable y deja de aceptar daño tras pasar a Defeated. La secuencia se arma una vez por instancia y se desuscribe al desactivar el componente. Alvida sana, Vulnerable y un Bazooka fallido dejan la interfaz oculta.

El cierre permite terminar el Bazooka ganador y espera a que el Animator complete el estado `Defeat` y el renderer muestre `Defeat_08`. El panel inferior muestra «¡Voy a ser el Rey de los Piratas!» durante 3,2 segundos, con Luffy como hablante. Después, el mismo panel dice **FIN DEL NIVEL — EL BARCO DE ALVIDA**. La cámara conserva la escena y la pose final permanece visible.

El proyecto carecía de un sistema narrativo funcional. `StoryPanel` reutiliza el Canvas de Unity en espacio de mundo y admite dos líneas de texto para poder usar el mismo componente de presentación con otros personajes. El único diálogo de esta etapa es el de Luffy. Coby sigue presente con su comportamiento habitual.

## Controles y reinicio

Al recibir el evento se bloquea la entrada de ataques normales. Al terminar la retracción del remate, `RunState` pasa a `LevelComplete` y la arena bloquea movimiento, ataques nuevos y recepción de daño de Luffy. El estado de partida previo permanece en memoria mientras se muestra la escena. La UI de victoria usa un único panel propiedad de la escena.

Enter, desde el panel final, inicia una partida nueva por la misma ruta de recarga que usa `PrototypeRun`. El destino se conserva desde el primer tramo. Se descarga el panel anterior y se restablecen los objetivos y recursos. R conserva su función exclusiva de Game Over. El recorrido conserva el orden `PrototypeMovement → PrototypeForwardDeck → PrototypeCargoDeck → PrototypeAftDeck → AlvidaArena`.

## Validación

Unity 6000.6.7f1. Los resultados históricos de LEVEL-005 fueron **156/156 EditMode** y **162/162 PlayMode**. La evidencia nueva se guarda en `Logs/LEVEL-006/`.

Las suites nuevas aprobaron **156/156 EditMode** y **163/163 PlayMode**. La prueba añadida en la arena verifica derrota válida, espera del clip, panel único, bloqueo de ataques después de la victoria y reinicio con Alvida a 750 HP y la presentación oculta. Las suites conservaron las regresiones de combate y progresión. [XML de EditMode](../Logs/LEVEL-006/EditMode.xml) · [XML de PlayMode](../Logs/LEVEL-006/PlayMode.xml)

El recorrido gráfico de victoria aprobó **1/1**. La sonda empezó en `PrototypeMovement`, simuló las teclas mediante Input System y cruzó las cuatro salidas. Llegó a la arena con 55 HP, 2 vidas y 10,6 PE, y con los especiales habilitados por uso normal. Un Bazooka falló en Vulnerable y el siguiente impacto válido emitió un único `Defeated`. A partir del remate se quitó la cadencia fija de captura para observar el cierre a velocidad normal. El diálogo apareció unos 1,77 segundos después de la derrota y se leyó durante unos tres segundos reales. El panel final permaneció estable al probar ataques, movimiento y R. Enter volvió al inicio con 100 HP, tres vidas, 100 PE y los objetivos restablecidos. [XML](../Logs/LEVEL-006/victory.xml) · [Registro](../Logs/LEVEL-006/victory/recorrido-teclado.txt)

La ruta de Game Over también aprobó **1/1**. Llegó por las cuatro salidas, probó la caída en la arena y agotó las vidas ante Alvida. R devolvió el juego al inicio. [XML](../Logs/LEVEL-006/negative.xml) · [Reinicio tras Game Over](../Logs/LEVEL-006/negative/20-reinicio.png)

La interfaz quedó visible y legible en las capturas de la cámara, por debajo de las plataformas. Coby puede superponerse parcialmente con Alvida en la pose final debido a su posición en la escena. [Remate](../Logs/LEVEL-006/victory/23b-bazooka-palmas.png) · [Defeated](../Logs/LEVEL-006/victory/24-defeated.png) · [Defeat_08 antes del diálogo](../Logs/LEVEL-006/victory/25-defeat-08.png) · [Diálogo](../Logs/LEVEL-006/victory/26-dialogo.png) · [Fin del nivel](../Logs/LEVEL-006/victory/27-fin-del-nivel.png) · [Panel estable](../Logs/LEVEL-006/victory/28-final-estable.png) · [Reinicio](../Logs/LEVEL-006/victory/29-reinicio.png)

## Archivos

- `AlvidaArena.unity` enlaza el cierre al jefe, Luffy y la cámara.
- `AlvidaLevelEnding.cs` y `StoryPanel.cs`, con sus metadatos, gestionan la secuencia y su presentación.
- `RunState.cs` y `PrototypeRun.cs` distinguen el nivel completado y permiten reiniciar desde victoria.
- `Game.Runtime.asmdef` referencia la interfaz de Unity ya instalada. `DeckTransitionTests.cs` cubre las condiciones de victoria, controles, retención de la pose y limpieza.

## Pendientes y Git

Quedan la geometría y el arte definitivos de las cubiertas, los diálogos a lo largo del barco, la integración de los cinco puntos narrativos previstos, el evento sin función de `AlvidaIdlePreview`, el pulido menor de Gatling y Bazooka y las superposiciones en el impacto.

Trabajo local en `feature/alvida-boss` sobre `4ff91d3b37807fe75fd78a8956ff2acf9c627504`. Se conserva el stash de Coby `94cc8cd` y la configuración local de `organizationId`.
