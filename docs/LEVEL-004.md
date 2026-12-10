# LEVEL-004 — Cuarto tramo del barco de Alvida

| Orden de build | Escena en `Assets/_Game/Scenes/` | Aparición de Luffy | Condición de avance |
| --- | --- | --- | --- |
| 0 | `PrototypeMovement.unity` | (−1,62; 0,48) | Derrotar a los tres espadachines. La ficha sigue siendo opcional. |
| 1 | `PrototypeForwardDeck.unity` | (−1,45; −0,20) | Derrotar al pistolero de cubierta. |
| 2 | `PrototypeCargoDeck.unity` | (−2,10; −0,20) | Derrotar al pistolero de bodegas. |
| 3 | `PrototypeAftDeck.unity` | (−1,80; −0,20) | Cubierta provisional previa a la arena. Aquí termina el recorrido de esta etapa. |

LEVEL-001 sitúa los encuentros mixtos y una oleada antes de la arena. Las escenas existentes de Alvida y especiales son bancos de prueba aislados. La cubierta de popa proporciona un acceso provisional con una plataforma de X −3 a 11, un foso a la derecha y un pistolero del prefab existente con ID propio. Reutiliza el jugador, los perfiles de combate, la cámara 2D, el HUD y los límites de LEVEL-003. El corpulento ya tiene implementación y pruebas, pero el plan lo ubica en un encuentro mixto y bodegas todavía carece de ese diseño. El objetivo provisional usa al pistolero existente de bodegas.

## Objetivo y persistencia

El `DeckEnemyObjective` de bodegas escucha el evento `DefeatedOnGround` y registra la oleada `prototype.cargo-deck.gunner` y la zona `prototype.cargo-deck`. La marca de `DeckExit`, situada en X 10,10, queda bloqueada hasta entonces. Al ponerse verde permite avanzar con E, cerca del marcador y con Luffy en el suelo y fuera de un ataque. El objetivo y la transición carecen de una recompensa adicional.

Las tres salidas reutilizan la carga asíncrona y el traspaso de LEVEL-002. Se conservan HP, medidor de defensa y resistencia, vidas, registro de objetivos y recompensas, energía, cooldowns y desbloqueos. Cada escena aporta un punto de aparición, un Luffy, una cámara y un HUD. Una caída usa el punto de aparición del tramo activo. Agotar HP sigue consumiendo vidas. Tras Game Over, R vuelve a `PrototypeMovement` con una partida nueva y los tres objetivos pendientes.

## Archivos

- `PrototypeCargoDeck.unity` conecta el objetivo con el tercer paso.
- `PrototypeAftDeck.unity` y su `.meta` aportan el destino.
- `EditorBuildSettings.asset` habilita las cuatro escenas del recorrido en orden.
- `DeckTransitionAssetTests.cs` y `DeckTransitionTests.cs` cubren la nueva conexión y amplían el recorrido automatizado hasta el cuarto tramo.

## Validación

Se usa Unity 6000.6.7f1. Los resultados históricos de LEVEL-003 fueron 156/156 EditMode, 162/162 PlayMode y 1/1 con cámara y teclado. Los resultados y capturas de LEVEL-004 se guardan en `Logs/LEVEL-004/`.

Las ejecuciones completas de LEVEL-004 terminaron con código 0 bajo la sesión Windows `jorge`. EditMode aprobó **156/156** y PlayMode **162/162**. La prueba de integración ampliada verificó los tres pasos, una carga por transición, la conservación del estado, la reaparición en los cuatro tramos y el reinicio completo. Las regresiones de movimiento, defensa, combate, especiales, enemigos, Alvida y Coby quedaron aprobadas. [XML de EditMode](../Logs/LEVEL-004/EditMode.xml) · [XML de PlayMode](../Logs/LEVEL-004/PlayMode.xml)

El recorrido gráfico obtuvo **1/1**. Una sonda temporal de PlayMode ejecutó el juego con cámara D3D11 y simuló el teclado mediante Input System, a 100 fotogramas de simulación por segundo. Cargó `PrototypeMovement` para iniciar y usó las tres interacciones con E para avanzar. Los golpes, las derrotas y la reaparición ocurrieron con las mecánicas de juego. [XML](../Logs/LEVEL-004/Teclado.xml) · [Registro de estados](../Logs/LEVEL-004/camara/recorrido-teclado.txt)

| Llegada | HP | Vidas | PE |
| --- | ---: | ---: | ---: |
| Cubierta delantera | 28 | 3 | 10,8 |
| Bodegas | 9 | 3 | 26,2 |
| Popa | 88 | 2 | 27,9 |
| Popa tras caer | 88 | 2 | 79,0 |
| Inicio tras Game Over y R | 100 | 3 | 100 |

El pistolero de bodegas provocó una pérdida de vida antes de abrir el tercer paso. Luffy llegó a popa con el HP y las vidas que tenía al salir de bodegas. Los PE siguieron recuperándose durante el recorrido, incluida la caída. Tras caer en popa el personaje volvió al punto de aparición local. Allí el pistolero agotó las dos vidas restantes. R volvió al inicio con el primer paso cerrado, los otros dos objetivos pendientes y Pistol como primer desbloqueo.

Las imágenes corresponden a la cámara de juego. El HUD se comprueba en la prueba automatizada. [Inicio](../Logs/LEVEL-004/camara/01-inicio.png) · [Primera salida](../Logs/LEVEL-004/camara/04-paso-abierto.png) · [Segunda salida](../Logs/LEVEL-004/camara/07-segunda-salida-abierta.png) · [Bodegas](../Logs/LEVEL-004/camara/09-llegada-bodegas.png) · [Objetivo de bodegas](../Logs/LEVEL-004/camara/10-objetivo-bodegas.png) · [Tercera salida](../Logs/LEVEL-004/camara/11-tercera-salida-abierta.png) · [Popa](../Logs/LEVEL-004/camara/13-llegada-popa.png) · [Reaparición](../Logs/LEVEL-004/camara/14-reaparicion.png) · [Reinicio](../Logs/LEVEL-004/camara/17-reinicio.png)

## Pendientes y Git

Las cubiertas siguen provisionales y falta el recorrido completo. Quedan el evento de animación sin función de `AlvidaIdlePreview`, el pulido del relevo de Gatling y la oclusión parcial del brazo posterior de Bazooka. El siguiente paso recomendado es definir la geometría y los encuentros definitivos que conducirán hacia la arena.

Trabajo local en `feature/alvida-boss`, sobre `1f7372074f3486e21ba5ad1da3e0a93fe283b3e6`. El stash de Coby `94cc8cd` se conserva. La modificación local previa de `organizationId` en `ProjectSettings/ProjectSettings.asset` se preservó. El hash del archivo coincide con el registrado al inicio.
