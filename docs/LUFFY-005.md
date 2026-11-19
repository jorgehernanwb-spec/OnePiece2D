# LUFFY-005 — Tres vidas, progreso de partida y Game Over

## 1. Auditoría

LUFFY-004B.1 publicaba una señal al llegar a cero de vida, desactivaba los componentes del jugador y recargaba la escena con R. Las caídas por debajo del escenario usaban un mecanismo independiente que vuelve al punto inicial y avisa a la cámara, al Animator y al combate. El espadachín deja de perseguir a Luffy cuando su vida es cero y emite `DefeatedOnGround` antes de desaparecer. El prototipo carecía de un registro fuera de los GameObjects y de un sistema de oleadas u objetos.

## 2. Arquitectura y archivos

| Archivo | Responsabilidad |
| --- | --- |
| `Assets/_Game/Scripts/Core/RunState.cs` | Tres vidas y transiciones válidas entre fases. |
| `Assets/_Game/Scripts/Core/RunProgress.cs` | Registro por ID de aparición y vida de enemigos, derrotas, zonas, oleadas y objetos. |
| `Assets/_Game/Scripts/Core/PrototypeRun.cs` | Instancia el estado de la partida activa y autoriza el reinicio total. |
| `Assets/_Game/Scripts/Player/LuffyDefeat.cs` | Cancela acciones, coordina la reaparición e inicia la secuencia final al perder la tercera vida. |
| `Assets/_Game/Scripts/Player/LuffyGameOverSequence.cs` | Espera apoyo, encuadra al jugador, interpola la pose de caída y mantiene el resultado. |
| `Assets/_Game/Scripts/Player/PrototypeRunHud.cs` | Un panel de vida, resistencia, vidas y mensaje de Game Over. |
| `Assets/_Game/Scripts/Player/PrototypeMovementBounds.cs`, `LuffyAnimation.cs`, `LuffyMotor.cs` | Reutilizan la reaparición, limpian la presentación y esperan un paso de física para renovar los contactos tras el teletransporte. |
| `Assets/_Game/Scripts/Combat/LuffyDefense.cs`, `DefenseTraining.cs` | Restauran recursos, aplican protección temporal y conservan los emisores de prueba. El HUD sale de DefenseTraining. |
| `Assets/_Game/Scripts/Camera/FollowCamera2D.cs` | Aplica enfoque solo durante la derrota final. El encuadre sigue respetando los límites existentes. |
| `Assets/_Game/Scripts/Enemies/PirateSwordsman.cs`, `PrototypeEncounterProgress.cs` | Registran al espadachín, su vida y su derrota, y contabilizan el encuentro de la segunda cubierta. |
| `Assets/_Game/Scripts/Items/RunPickup.cs`, `Assets/_Game/Prefabs/RunProgressToken.prefab` | Fichas de prueba con registro y recogida por ID. |
| `Assets/_Game/Scenes/PrototypeMovement.unity` | Conecta componentes y fichas en las cubiertas existentes. |
| `Assets/_Game/Tests/EditMode/RunProgressTests.cs`, `Assets/_Game/Tests/PlayMode/LuffyMovementTests.cs` | Verifican flujo de vidas, conservación de la partida, protección y reinicio. |

Se añadieron los `.meta` de los scripts y el prefab nuevos. Se conservaron los metadatos de la escena y de los activos existentes.

## 3. Estados de partida

| Fase | Resultado |
| --- | --- |
| Playing | Tres vidas iniciales. Un evento de derrota válido consume exactamente una vida. |
| Respawning | Con dos o una restantes, bloquea acciones durante **0,8 s** y vuelve al inicio sin recargar la escena. Reinicia las velocidades y restaura vida y resistencia. |
| FinalDefeat | Con cero vidas, mantiene los controles cancelados y comienza la secuencia final una sola vez. R se ignora todavía. |
| GameOver | La caída y la pausa terminaron. Se muestra **GAME OVER** y **Pulsa R para reiniciar**. |
| Restarting | Un único R válido recarga la escena. Se crea un estado nuevo con tres vidas y se restauran enemigos, recursos, objetos iniciales y cámara. |

Al reaparecer, la protección de **2 s** evita daño y consumo por bloqueo. Luffy puede moverse y atacar. Los valores de espera y protección se ajustan en `LuffyDefeat`. Las caídas normales siguen usando el flujo existente de reposicionamiento.

La derrota final espera apoyo y utiliza una caída visual de **0,55 s** y una pausa de **0,8 s**, configurables en `LuffyGameOverSequence`. Si tras **1,5 s** no hay apoyo, la pose se ubica en el último punto con apoyo registrado, como recurso de presentación. La vida permanece en cero. La pose existente se inclina y se conserva a ras del collider. Falta arte específico de caída y cuerpo tendido.

## 4. Conservación del progreso

Las pérdidas intermedias mantienen la escena y el mismo `RunProgress`. El registro existe aunque se destruya el GameObject enemigo. Cada espadachín se registra con un ID de instancia. El ejemplar de la segunda cubierta tiene un ID fijado en la escena. Los spawns con el mismo ID se rechazan en la partida activa. Los sobrevivientes conservan sus posiciones y puntos de vida. La derrota definitiva se registra al llegar a cero y se mantiene tras el desvanecimiento.

En la segunda cubierta hay un encuentro con el único espadachín del prototipo. Su señal de derrota completa esa oleada y esa zona y suelta una ficha identificada por el encuentro. La ficha inicial y la soltada usan el mismo receptor de recogida. Una ficha recogida conserva su registro y una ficha pendiente permanece en el mundo al perder una vida. Se conservan los accesos existentes, de modo que se puede volver desde el inicio. Este registro vive en memoria. Las fichas sirven para probar el flujo de objetos y carecen de inventario o recompensas definitivas.

## 5. Validación manual

1. Abre `PrototypeMovement`, pulsa Play y comprueba los tres indicadores de vida y ambas barras. Recoge la ficha amarilla de la primera cubierta.
2. Cruza el hueco y daña al espadachín. Deja que Luffy llegue a cero, verifica que queden dos vidas y que el regreso al inicio sea automático. Regresa al enemigo y comprueba que conserva su vida restante.
3. Derrota al espadachín y deja la ficha soltada en el suelo. Para provocar la segunda derrota tras vencer al pirata, pulsa F8 varias veces sin guardia ante el tirador de prueba. Vuelve a la cubierta y comprueba que el pirata sigue derrotado, la ficha soltada sigue disponible y la ficha inicial recogida sigue ausente.
4. Durante la protección tras reaparecer, prueba una entrada de ataque y un golpe de prueba. El ataque debe funcionar y la vida queda protegida hasta que termina la ventana.
5. Pierde la última vida e intenta pulsar R antes del mensaje. Espera la pose final y pulsa R después de GAME OVER. Verifica las tres vidas, las dos barras llenas, la ficha inicial y el espadachín restaurado.

## 6. Resultados y pendientes

- Unity 6000.6.7f1 ejecutó las suites completas con los archivos entregados. **71/71 EditMode y 50/50 PlayMode**, sin errores de compilación C#.
- Se verificaron las tres vidas, las pérdidas únicas, recuperación de recursos, cámara, protección y capacidad de atacar tras reaparecer, vida enemiga conservada, persistencia de derrota, zonas, oleada y fichas, cinemática única y reinicio total. Pasaron las regresiones anteriores.
- La primera ejecución reveló que los contactos del lugar anterior podían quedar visibles durante el primer paso tras teletransportar a Luffy. Se corrigió la lectura de apoyo para dejar que física renueve esos contactos. Ambas suites pasaron después de la corrección.

La temporización, la posición y los estados se prueban automáticamente. Falta revisar la presentación de la cinemática y los indicadores en la vista Game.
