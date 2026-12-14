# LEVEL-005 — Arena de Alvida en el recorrido

El build empieza en `PrototypeMovement` y habilita, en orden, `PrototypeForwardDeck`, `PrototypeCargoDeck`, `PrototypeAftDeck` y `AlvidaArena`. Cada paso usa E y conserva la sesión existente. La arena termina el recorrido de esta etapa.

## Entrada desde popa

El pistolero de popa es el objetivo provisional. Su derrota asentada registra la oleada `prototype.aft-deck.gunner` y la zona `prototype.aft-deck` mediante `DeckEnemyObjective`. El marcador en X 10,10 pasa a verde y acepta E cuando Luffy se acerca por el suelo. Se reutiliza el bloqueo de carga de `PrototypeRun`. El encuentro carece de recompensa adicional y la arena carece de salida de vuelta.

El traspaso conserva HP, defensa, resistencia, vidas, energía, cooldowns, desbloqueos y objetivos. El orden de primer uso sigue siendo Pistol, Gatling y Bazooka. Los sectores anteriores proporcionan blancos normales. En Vulnerable, el componente existente `AlvidaFinisherFunding` permite lanzar el remate con energía insuficiente según las reglas vigentes. El HUD indica qué especial usar si la secuencia está pendiente. Un fallo mantiene a Alvida Vulnerable y el cooldown sigue aplicándose.

## Arena y combate

`Assets/_Game/Scenes/AlvidaArena.unity` se basa en la geometría y los perfiles de `BazookaCombatPreview`. La arena usa el prefab `AlvidaMovementPreview` con `AlvidaCombat`, `AlvidaBoss` y su presentación existente. Arranca en fase 1 con 750 HP y ataques automáticos. La copia de campaña prescinde de los mandos de depuración y del blanco de entrenamiento. El banco técnico sigue disponible en el editor.

Luffy aparece en (0; 0,91) y Alvida en (−2; 0,05) antes de asentarse. La cámara fija encuadra las plataformas, de X −5 a 3 y de X 4 a 7, y el hueco entre ellas. Luffy queda limitado entre X −4,6 y 6,6. El HUD habitual muestra HP, defensa, vidas y PE. `AlvidaArenaHud` lee los HP y el estado del jefe.

Al bajar de la mitad de HP, Alvida cambia a fase 2. Al alcanzar Vulnerable conserva 1 HP. El evento `AlvidaBoss.Defeated` reconoce la victoria cuando conecta un Bazooka en ese estado. La presentación existente reproduce la derrota y mantiene `Defeat_08` en la arena. Ese evento queda disponible para el cierre narrativo.

## Caída y reinicio

El hueco usa el punto de aparición local. Perder una vida usa la secuencia habitual y conserva el estado del jefe porque la arena sigue cargada. Tras Game Over, R vuelve a `PrototypeMovement` con una sesión nueva. La arena se crea con 750 HP al volver a alcanzarla en otra partida.

## Archivos

- `PrototypeAftDeck.unity` añade el objetivo y el cuarto paso. `AlvidaArena.unity` y su metadato añaden el destino.
- `AlvidaArenaHud.cs` y su metadato añaden la barra y el estado de Alvida. `EditorBuildSettings.asset` incorpora la arena.
- `DeckTransitionAssetTests.cs` y `DeckTransitionTests.cs` amplían la cobertura de escenas, persistencia, fases, reaparición y reinicio.

## Validación

Unity 6000.6.7f1. Los resultados históricos de LEVEL-004 fueron 156/156 EditMode, 162/162 PlayMode y 1/1 con cámara y teclado. La evidencia de LEVEL-005 se guarda en `Logs/LEVEL-005/`.

Las ejecuciones nuevas bajo la sesión Windows `jorge` aprobaron **156/156 EditMode** y **162/162 PlayMode**. La prueba de integración verifica las cuatro cargas y la continuidad de estado, la entrada con una Alvida de 750 HP, la fase 2, Vulnerable con 1 HP, la conservación del jefe tras perder una vida y el reinicio al comienzo. También pasaron las regresiones de especiales, enemigos y Coby. [XML de EditMode](../Logs/LEVEL-005/EditMode.xml) · [XML de PlayMode](../Logs/LEVEL-005/PlayMode.xml)

Se ejecutaron dos recorridos separados con cámara D3D11 y teclado simulado mediante Input System. Ambos iniciaron en `PrototypeMovement`, derrotaron a los enemigos con los controles normales y avanzaron por las cuatro salidas. La sonda leía el estado para decidir qué teclas pulsar y registrar los resultados. Las derrotas de la ruta jugable provinieron de los golpes del juego.

La ruta de victoria llegó a la arena con **55 HP, 2 vidas y 10,6 PE** al asentarse. Los tres especiales estaban habilitados por uso normal en las cubiertas. Tras cruzar de un salto a la segunda plataforma de la arena, la sonda usó Bazooka y Pistol desde el otro lado del hueco. El primer Bazooka redujo a Alvida de 750 a 685 HP. Se observó fase 2 y Vulnerable con 1 HP. Un Bazooka lanzado en sentido contrario dejó a Alvida Vulnerable. Un impacto posterior emitió un solo `Defeated`. `Defeat_08` siguió visible al comprobarla dos segundos después. La primera estrategia de prueba cuerpo a cuerpo agotó las vidas en fase 1. El ajuste fue únicamente una secuencia de controles distinta. [XML de victoria](../Logs/LEVEL-005/victory.xml) · [Registro](../Logs/LEVEL-005/victory/recorrido-teclado.txt)

La ruta negativa llegó igualmente desde el inicio, cayó en el hueco y reapareció dentro de la arena con 55 HP y dos vidas. Alvida agotó las vidas restantes. R volvió al inicio con **100 HP, 3 vidas, 100 PE**, Pistol como primer uso pendiente y los cuatro objetivos restablecidos. [XML de reinicio](../Logs/LEVEL-005/negative.xml) · [Registro](../Logs/LEVEL-005/negative/recorrido-teclado.txt)

Una repetición de victoria aprobó **1/1** y verificó dos renderizadores de palma activos en el impacto final. La imagen conserva la superposición parcial con Alvida y Coby. Un Bazooka posterior a la derrota terminó con el contador de `Defeated` en uno y `Defeat_08` visible. [Impacto final](../Logs/LEVEL-005/victory-palmas/23b-bazooka-palmas.png) · [XML de repetición](../Logs/LEVEL-005/victory-palmas.xml)

Capturas del render de cámara en PlayMode. La capa de interfaz se revisa por sus referencias y componentes. Se conserva el Coby de la escena base y su presentación puede coincidir en pantalla con Alvida. [Salida de popa](../Logs/LEVEL-005/victory/15-salida-arena.png) · [Carga](../Logs/LEVEL-005/victory/16-carga-arena.png) · [Entrada](../Logs/LEVEL-005/victory/17-entrada-arena.png) · [Inicio del combate](../Logs/LEVEL-005/victory/19-inicio-combate.png) · [Fase 1](../Logs/LEVEL-005/victory/18-fase-1.png) · [Fase 2](../Logs/LEVEL-005/victory/20-fase-2.png) · [Vulnerable](../Logs/LEVEL-005/victory/21-vulnerable.png) · [Defeated](../Logs/LEVEL-005/victory/24-defeated.png) · [Defeat_08](../Logs/LEVEL-005/victory/25-defeat-08.png) · [Reaparición](../Logs/LEVEL-005/negative/18-reaparicion.png) · [Game Over](../Logs/LEVEL-005/negative/19-game-over.png) · [Reinicio](../Logs/LEVEL-005/negative/20-reinicio.png)

## Pendientes y Git

Siguen pendientes la geometría definitiva de las cubiertas, el evento sin función de `AlvidaIdlePreview`, el pulido de Gatling, la oclusión menor del brazo posterior de Bazooka y los diálogos y el cierre narrativo. La siguiente tarea recomendada es conectar el cierre al evento `AlvidaBoss.Defeated`.

Trabajo local sobre `1191179a0e51fbdbb7fde48d62fcd72502cd0fba` en `feature/alvida-boss`. Se conserva el stash de Coby `94cc8cd` y el valor de `organizationId`.
