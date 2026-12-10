# LEVEL-002 — Primera transición del barco de Alvida

## Escenas y salida

| Tramo | Escena | Aparición de Luffy | Contenido |
| --- | --- | --- | --- |
| 1 | `Assets/_Game/Scenes/PrototypeMovement.unity` | (−1,62; 0,48) antes de asentar | Cubierta original, Coby, enemigos y primer encuentro de espadas. El paso está en X 12,20, antes de la plataforma baja de la cubierta central. |
| 2 | `Assets/_Game/Scenes/PrototypeForwardDeck.unity` | (−1,45; −0,20) | Cubierta provisional, foso a estribor y un pistolero del prefab existente. Sirve para probar movimiento, cámara, reaparición y fin de partida. |

Se creó un destino pequeño porque las demás escenas son bancos aislados y reutilizarlas como destino habría mezclado sus pruebas con la campaña. El build habilita solo estos dos tramos. La cubierta provisional no conecta con Alvida ni inaugura un tercer tramo. [Build](../ProjectSettings/EditorBuildSettings.asset) · [Auditoría](LEVEL-001.md)

`PrototypeEncounterProgress` marca la oleada al recibir la señal de derrota asentada de los tres espadachines. En ese mismo flujo registra la zona y genera la ficha. El paso consulta `RunProgress.IsWaveComplete`. La ficha sigue siendo una recompensa opcional. Cuando el indicador está verde, el jugador se acerca por el suelo y pulsa **E** para avanzar. La orden se acepta fuera de un ataque y cuando la sesión está jugando y Luffy puede combatir. El tramo 2 carece de un paso de vuelta. [Encuentro](../Assets/_Game/Scripts/Enemies/PrototypeEncounterProgress.cs) · [Paso de cubierta](../Assets/_Game/Scripts/Core/DeckExit.cs)

## Estado y reaparición

`PrototypeRun` abre una carga asíncrona en modo Single y bloquea otra solicitud mientras esté pendiente. El traspaso contiene únicamente datos y queda asociado a la ruta destino. El `PrototypeRun` de llegada lo consume antes de que despierten defensa y especiales. El jugador, la cámara y el HUD de la escena anterior se descargan con ella. El HUD muestra los PE y el siguiente especial requerido junto a las barras existentes.

| Dato | Al avanzar | Al caer en un hueco | Al perder una vida | R tras Game Over |
| --- | --- | --- | --- | --- |
| HP y defensa | Se trasladan el HP actual y el medidor de defensa, incluidos sus temporizadores. | Se conserva el estado vivo. | Se restauran las barras conforme a la reaparición existente. | Estado inicial de una partida nueva. |
| Vidas | Se conserva la instancia de `RunState`. | Se conservan. | Se resta una. | Tres vidas. |
| Energía, cooldown, desbloqueos y objetivos | Se conserva la misma instancia de `RunProgress`, incluido `SpecialPowerState`. | Se conservan. | Se conservan. | Se crea un registro nuevo. |
| Enemigos y objetos | Se conservan sus IDs y registros. El tramo destino tiene un ID propio de pistolero y carece de otra instancia del drop de la oleada. | Se conservan. | Se conservan. | Vuelven los encuentros y objetos iniciales. |
| Coordenadas | La escena destino aporta su spawn. | Se vuelve al spawn del tramo actual. | La cinemática usa el spawn del tramo actual. | Se vuelve a la escena inicial de la partida. |

Los dos Luffy enlazan los componentes y perfiles de Pistol, Gatling y Bazooka ya validados. La financiación de remate de Alvida pertenece a sus escenas. La transición bloquea daño y nuevos lanzamientos en el actor saliente mientras carga el destino. Los controles y la cámara vuelven con el actor de llegada. La cámara del segundo tramo sigue su propio punto de aparición y sus límites. No se añadió el guardado entre sesiones. [Estado](../Assets/_Game/Scripts/Core/PrototypeRun.cs) · [Defensa](../Assets/_Game/Scripts/Combat/LuffyDefense.cs) · [HUD](../Assets/_Game/Scripts/Player/PrototypeRunHud.cs)

## Validación

Unity 6000.6.7f1 ejecutó la prueba específica de PlayMode en la copia temporal. La prueba prepara bajas deterministas para comprobar el evento de oleada real, la ficha sin recoger, E antes y después del objetivo, una única carga, HP y defensa, vidas, energía, cooldown y progresión. También verifica control y cámara en destino, caída en ambos tramos, pérdida de vida en destino y reinicio con R desde Game Over. [Resultado específico](../Logs/LEVEL-002/PlayMode-Transicion.xml)

La suite completa de EditMode pasó **156/156**, incluida la comprobación de escenas y referencias del build. Los resultados históricos de LEVEL-001 fueron **155/155 EditMode** y **161/161 PlayMode**. La primera suite de PlayMode de LEVEL-002 pasó las 161 pruebas previas y falló la nueva al recoger por contacto la ficha que debía quedar pendiente. Se ajustó únicamente la preparación de la prueba, que ahora coloca la ficha lejos del paso después del evento de la oleada. [XML final de EditMode](../Logs/LEVEL-002/EditMode-Final.xml) · [Primera suite de PlayMode](../Logs/LEVEL-002/PlayMode.xml)

Una ejecución separada de PlayMode con cámara y entrada de teclado simulada por Input System pasó **1/1**. Luffy cruzó el primer hueco, derrotó a los tres espadachines con controles de combate, obtuvo el registro de la ficha y avanzó con E. Llegó con **28 HP, 3 vidas y 10,8 PE**. La energía siguió recuperándose entre el marcador y el registro de llegada. Después cayó en el hueco de la cubierta provisional y reapareció allí con 28 HP y tres vidas. El pistolero agotó las vidas restantes. Tras Game Over, R volvió a `PrototypeMovement` con 100 HP, tres vidas, 100 PE y Pistol como primer desbloqueo pendiente. [XML del recorrido](../Logs/LEVEL-002/Teclado-final.xml) · [Registro de estados](../Logs/LEVEL-002/teclado-final/recorrido-teclado.txt)

La suite final de PlayMode pasó **162/162** con Unity 6000.6.7f1 y el cliente de licencia de la sesión Windows `jorge`. Incluye la prueba de transición con la ficha sin recoger y las pruebas previas de Pistol, Gatling, Bazooka y Alvida. [XML final de PlayMode](../Logs/LEVEL-002/PlayMode-Final.xml)

El primer recorrido de teclado reveló que la plataforma baja obstaculizaba la aproximación al marcador situado en X 17,20. El recorrido final pasó con el marcador en X 12,20. Las capturas registran el encuadre de la cámara en PlayMode. La prueba automatizada comprueba por separado la instancia única del HUD. [Paso abierto](../Logs/LEVEL-002/teclado-final/04-paso-abierto.png) · [Llegada](../Logs/LEVEL-002/teclado-final/05-llegada.png) · [Reaparición](../Logs/LEVEL-002/teclado-final/06-reaparicion.png) · [Game Over](../Logs/LEVEL-002/teclado-final/08-game-over.png) · [Reinicio](../Logs/LEVEL-002/teclado-final/09-reinicio.png)

## Archivos y pendientes

- Escena `PrototypeMovement`, nueva `PrototypeForwardDeck` con su metadato y lista de escenas del build.
- Nuevo `DeckExit` con su metadato. Adaptaciones localizadas de `PrototypeRun`, `LuffyDefense`, `LuffySpecialPowers` y `PrototypeRunHud`.
- `DeckTransitionAssetTests` y `DeckTransitionTests` con metadatos.
- Este informe. Se conserva el informe local de LEVEL-001.

La cubierta sigue siendo provisional. El evento sin función de `AlvidaIdlePreview` sigue pendiente y esa vista queda fuera del build. No hay integración con la batalla ni cambio en la lógica de Alvida o Coby. El trabajo queda local en `feature/alvida-boss`, sobre `883659590bc727a2be6551f2e1b35d0d654ddf2a`, con el stash de Coby `94cc8cd` intacto.
