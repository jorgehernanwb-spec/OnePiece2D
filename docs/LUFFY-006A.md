# LUFFY-006A — Encuentro de tres espadachines

## 1. Auditoría y configuración

`PrototypeMovement` tenía un espadachín en la segunda cubierta. Su prefab ya incluía movimiento, persecución, salto, sable, reacción y derrota. Las hitboxes ya guardaban un registro por receptor durante cada ataque y consultaban `CombatRules`. LUFFY-005 registraba vida y derrota por ID y mantenía la escena tras perder una vida. El encuentro completaba su oleada y soltaba la ficha al asentarse el único espadachín.

La segunda cubierta ahora contiene tres instancias del mismo prefab, con ID `prototype.central-deck.swordsman.01`, `.02` y `.03`. Sus anclajes horizontales son **11,55**, **10,25** y **12,55**. Los tres empiezan sobre el tramo abierto de la cubierta. Cada uno usa sus **85 HP**, el collider, los sprites y las animaciones del prefab.

## 2. Arquitectura y archivos

| Archivo | Cambio |
| --- | --- |
| `Assets/_Game/Scripts/Enemies/AttackTurnQueue.cs` | Cola FIFO de candidatos preparados, permisos activos e intervalo entre turnos. |
| `Assets/_Game/Scripts/Enemies/SwordsmanEncounter.cs` | Coordina miembros, activación, aproximación y regreso de supervivientes. |
| `Assets/_Game/Scripts/Enemies/PirateSwordsman.cs` | Solicita y libera turnos en las transiciones existentes. Guarda el punto seguro de cada instancia. |
| `Assets/_Game/Scripts/Enemies/SwordsmanMotor.cs` | Ajusta la aproximación entre compañeros y permite restablecer posición y velocidades tras perder una vida. |
| `Assets/_Game/Scripts/Enemies/PrototypeEncounterProgress.cs` | Completa la oleada y genera una sola ficha cuando los tres están definitivamente derrotados. |
| `Assets/_Game/Scenes/PrototypeMovement.unity` | Dos instancias nuevas y un coordinador de la cubierta. |
| `Assets/_Game/Tests/EditMode/AttackTurnQueueTests.cs`, `Assets/_Game/Tests/PlayMode/LuffyMovementTests.cs` | Prueban turnos y la integración del grupo y actualizan los casos de un solo enemigo. |

Los dos scripts y la prueba EditMode nuevos incluyen sus metadatos. Los prefabs y las animaciones conservan sus referencias. La selección de objetivo, detección de suelo y salto siguen usando los componentes existentes.

## 3. Turnos, combate y progreso

| Parámetro de Swordsman Encounter | Valor inicial |
| --- | --- |
| Maximum Attackers | 1 atacante. El permiso abarca preparación, impacto y salida del estado Attack. |
| Attack Interval | 0,22 s después de liberar un ataque. |
| Desired Separation | 0,85 unidades. |
| Approach Distance | 2,2 unidades desde Luffy para ajustar la aproximación. |
| Activation Radius | 9 unidades alrededor del coordinador, combinado con la detección propia de cada enemigo. |

- Los candidatos que ya tienen alcance, apoyo y recuperaron su corte entran en orden de llegada. Un candidato que sale de alcance o pierde apoyo deja la cola. Un ataque que termina o se interrumpe libera el turno. Los miembros pueden pasar físicamente entre sí. Dentro de la distancia de aproximación, un perseguidor reduce su velocidad si tiene un compañero próximo delante.
- Cada hitbox de Luffy puede alcanzar varios enemigos dentro de su caja. El registro de contactos se aplica a cada receptor. La regla de bandos protege al dueño y a sus aliados y conserva el daño de balas reflejadas sobre piratas.
- Cada derrota registra su propio ID y usa la caída, los **2 s** tendido y los **0,5 s** de fade del prefab. `DefeatedOnGround` se mantiene como señal para futuras recompensas.
- Perder una vida devuelve a los supervivientes a sus anclajes y cancela su acción en curso. Sus puntos de vida y los IDs derrotados se mantienen. Las caídas ordinarias de Luffy siguen usando el reposicionamiento habitual. La oleada y la ficha de prueba corresponden al grupo completo. Tras GAME OVER, R restaura los tres miembros de la escena.

## 4. Validación manual

1. En `PrototypeMovement`, cruza el primer hueco. Verifica tres piratas separados en la segunda cubierta. Acércate, retrocede y sube a la primera plataforma para observar persecución, turnos y saltos alcanzables.
2. Deja que varios se acerquen. Comprueba que uno complete su corte antes del siguiente. Prueba J contra el más próximo, K cuando haya dos dentro del área, JKK para derribarlos y K en el aire con un enemigo debajo.
3. Derrota a dos, baja la vida al tercero y deja que Luffy pierda una vida. Vuelve a la segunda cubierta. Debe quedar únicamente el superviviente, en su punto seguro y con su vida previa. Al vencerlo, comprueba que aparezca una sola ficha.
4. Tras Game Over, pulsa R. Verifica las tres vidas y los tres espadachines con su salud inicial.

## 5. Pruebas y pendientes

- Unity 6000.6.7f1 ejecutó las suites completas en una copia temporal con los archivos entregados. **79/79 EditMode y 56/56 PlayMode**, sin errores de compilación C#.
- Se comprobaron los tres anclajes e IDs, la persecución simultánea, el límite activo y la primera ronda sin repetir turno. J, K, barrido y AirKick validaron alcance, daño independiente, impacto único, derribo, recuperación y la protección de aliados.
- Se comprobaron derrota y desaparición individuales, derrota de dos miembros con salud conservada del superviviente, ausencia de recompensas duplicadas y restauración de los tres tras GAME OVER y R. Pasaron las regresiones anteriores.

La separación es una ayuda local de aproximación. En corredores estrechos las siluetas pueden cruzarse. Queda pendiente revisar en Game la lectura de turnos y la separación visual. El prototipo contiene una sola oleada de grupo.
