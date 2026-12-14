# LEVEL-003 — Tercer tramo jugable del barco de Alvida

El build recorre tres escenas en este orden. Los bancos de prueba siguen disponibles en el editor.

| Tramo | Escena en `Assets/_Game/Scenes/` | Aparición de Luffy | Objetivo y salida |
| --- | --- | --- | --- |
| 1 | `PrototypeMovement.unity` | (−1,62; 0,48) | Derrotar a los tres espadachines de cubierta central y pulsar E sobre el paso verde. La ficha sigue siendo opcional. |
| 2 | `PrototypeForwardDeck.unity` | (−1,45; −0,20) | Derrotar al pistolero que ya ocupa esta cubierta. Al asentarse su derrota, el marcador en X 10,10 se vuelve verde y admite E. El foso queda a la derecha del paso. |
| 3 | `PrototypeCargoDeck.unity` | (−2,10; −0,20) | Acceso provisional a bodegas, con piso de otro color, foso y una instancia del prefab existente de pistolero. El recorrido de esta etapa llega hasta aquí. |

LEVEL-001 sitúa la exploración y los encuentros de cubierta antes de la conexión con Alvida. Sus restantes escenas son bancos aislados. Una cubierta provisional conserva esos bancos y permite validar la progresión antes de montar el acceso definitivo a bodegas. El pistolero del tercer tramo usa su propio ID de partida. El objetivo del segundo tramo es provisional hasta que se defina su encuentro definitivo.

## Transición y estado

`DeckEnemyObjective` escucha `DefeatedOnGround` del pistolero del segundo tramo. Registra `prototype.forward-deck.gunner` y la zona `prototype.forward-deck` en `RunProgress`. La salida usa ese mismo ID de oleada. El objetivo no genera otro objeto. El primer encuentro conserva su propio registro y su ficha.

Las dos salidas usan `DeckExit` y el traspaso asíncrono de `PrototypeRun` de LEVEL-002. El destino consume el traspaso asociado a su escena. Reutiliza las instancias de `RunState` y `RunProgress`, incluidos los objetivos, recompensas, especiales, PE y cooldowns, y recibe el HP y el medidor de defensa. Cada escena tiene su propio Luffy, HUD y cámara. Las salidas son de avance y se bloquea una carga simultánea.

Una caída vuelve al punto de aparición del tramo activo. Agotar el HP consume una vida según las reglas existentes. Tras Game Over, R carga `PrototypeMovement` y crea una partida nueva. El primer paso vuelve a estar bloqueado y el registro del segundo objetivo empieza vacío.

## Cambios

- `PrototypeForwardDeck.unity` incorpora el segundo paso y conecta el evento del pistolero existente. `PrototypeCargoDeck.unity` y su metadato añaden el destino.
- `EditorBuildSettings.asset` habilita el tercer tramo. `DeckExit.cs` permite configurar el mensaje del objetivo bloqueado.
- `DeckEnemyObjective.cs` y su metadato registran el objetivo del segundo tramo.
- `DeckTransitionAssetTests.cs` verifica el orden, las referencias y las salidas. `DeckTransitionTests.cs` verifica las dos cargas, el estado, las caídas y el reinicio en el recorrido ampliado.

## Validación

Unity 6000.6.7f1 con el cliente de licencia de Windows `jorge`. Los resultados de referencia de LEVEL-002 fueron 156/156 EditMode, 162/162 PlayMode y 1/1 con cámara y teclado. La primera prueba específica de LEVEL-003 llegó a abrir la segunda salida, pero intentó relanzar Pistol cuando correspondía Gatling. Se corrigió la preparación de la prueba para seguir la secuencia de desbloqueo existente.

Al retomar el trabajo, las escenas, el objetivo y las pruebas ya estaban implementados. Quedaba recuperar el resultado final de PlayMode y cerrar este informe. Unity había terminado las tres ejecuciones con código 0. Los nueve archivos de implementación, configuración del recorrido y pruebas coinciden por hash con la copia validada. Se recuperaron los resultados sin volver a ejecutar las suites.

| Ejecución de LEVEL-003 | Resultado |
| --- | --- |
| [EditMode completo](../Logs/LEVEL-003/EditMode.xml) | **156/156** |
| [PlayMode completo](../Logs/LEVEL-003/PlayMode.xml) | **162/162** |
| [PlayMode con cámara y teclado](../Logs/LEVEL-003/Teclado.xml) | **1/1** |

PlayMode verificó ambos bloqueos, una carga por salida, transferencia de HP, defensa, vidas, energía, cooldowns y progreso, una cámara y un HUD por tramo, y ausencia de salida de retorno y de recompensas duplicadas. También verificó las caídas en los tres tramos y el reinicio de los objetivos tras Game Over. Las pruebas de Pistol, Gatling, Bazooka, enemigos, Alvida y Coby pasaron en la misma suite.

El recorrido gráfico aprobó **1/1**. Una sonda temporal a 100 fotogramas de simulación por segundo envió únicamente teclas a Input System después de cargar `PrototypeMovement`. Cruzó el hueco inicial, derrotó a los tres espadachines, activó E, derrotó al pistolero y activó E de nuevo. Entró al segundo tramo con 28 HP, 3 vidas y 10,8 PE. Entró a bodegas con 9 HP, 3 vidas y 26,2 PE al asentarse. Conservó el registro de ambos objetivos y la progresión de especiales alcanzada con los ataques. La energía continuó su recuperación normal entre capturas. [XML del recorrido](../Logs/LEVEL-003/Teclado.xml) · [Registro](../Logs/LEVEL-003/camara/recorrido-teclado.txt)

En bodegas, la sonda movió a Luffy hasta el foso. Reapareció en bodegas con 9 HP y tres vidas. Después se expuso al pistolero hasta agotar las vidas y pulsó R. Volvió al inicio con 100 HP, tres vidas, 100 PE y Pistol como primer especial pendiente. La sonda comprobó que el primer paso se cerró y que el segundo objetivo volvió a estar incompleto.

Las capturas son del render de la cámara. El HUD de Unity se comprueba por separado en la prueba de integración. [Inicio](../Logs/LEVEL-003/camara/01-inicio.png) · [Primera salida](../Logs/LEVEL-003/camara/04-paso-abierto.png) · [Segundo tramo](../Logs/LEVEL-003/camara/05-llegada-segundo.png) · [Segundo paso bloqueado](../Logs/LEVEL-003/camara/06-segunda-salida-bloqueada.png) · [Segundo paso habilitado](../Logs/LEVEL-003/camara/07-segunda-salida-abierta.png) · [Transición](../Logs/LEVEL-003/camara/08-transicion.png) · [Llegada a bodegas](../Logs/LEVEL-003/camara/09-llegada-bodegas.png) · [Reaparición](../Logs/LEVEL-003/camara/10-reaparicion.png) · [Reinicio](../Logs/LEVEL-003/camara/13-reinicio.png)

## Pendientes

Las cubiertas son provisionales y las siete escenas originales aún no forman un recorrido. Quedan pendientes el evento sin función de `AlvidaIdlePreview` y los detalles de presentación de Gatling y Bazooka. La próxima tarea recomendada es definir el encuentro y la geometría definitiva de estas cubiertas antes de conectar un nuevo tramo.

Rama `feature/alvida-boss` sobre `ed835efbfa405ea635ba3230d1dbd0c2073a5c3e`, sincronizada con su referencia remota local. Trabajo pendiente de commit y stash de Coby `94cc8cd` conservado. Al retomar también apareció una diferencia local en el campo `organizationId` de `ProjectSettings/ProjectSettings.asset`, ajena a los cambios de LEVEL-003 y preservada.
