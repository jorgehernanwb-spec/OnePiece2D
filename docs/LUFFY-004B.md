# LUFFY-004B — Pirata espadachín

## 1. Auditoría

Se revisaron LUFFY-001 a LUFFY-004C, el contrato `DamageReceiver`, las hitboxes, el rebote de proyectiles y la defensa de Luffy. Las hitboxes y los proyectiles usaban filtros distintos. Ahora ambos consultan la misma regla de identidad y bando antes de aplicar un impacto.

La carpeta del espadachín contiene 40 PNG transparentes de 640 × 448. Se encontraron ocho grupos.

| Grupo | Fotogramas |
| --- | --- |
| Idle, Hit, Knockback, Fall y GetUp | 4 cada uno |
| Walk | 8 |
| SlashHorizontal y SlashUpward | 6 cada uno |

Se importaron como Sprite Single, Bilinear y sin compresión, con 206 PPU y pivote centrado y ajustado a la base visible de cada cuadro. El Idle de 338 píxeles mide aproximadamente 1,64 unidades de altura visible, cerca de un 6 % más que el Idle de Luffy. La silueta del arma y las piernas abiertas ensanchan algunas poses. El collider físico mide 0,72 × 1,65 y cubre el cuerpo.

## 2. Arquitectura y archivos

| Ruta | Responsabilidad |
| --- | --- |
| `Assets/_Game/Scripts/Enemies/PirateSwordsman.cs` | Vida, percepción de Luffy, decisiones de estado, reacciones y derrota. |
| `Assets/_Game/Scripts/Enemies/SwordsmanMotor.cs` | Rigidbody2D, orientación y consultas de suelo, obstáculos y línea de visión. |
| `Assets/_Game/Scripts/Enemies/SwordsmanSword.cs` | Alcance temporal del corte y tiempo de recuperación. Usa `AttackHitbox`. |
| `Assets/_Game/Scripts/Enemies/SwordsmanPresentation.cs` | Selección de clips, giro visual y opacidad. |
| `Assets/_Game/Scripts/Combat/CombatRules.cs` | Filtra destinatarios por identidad, disponibilidad y bando. Un origen ambiental independiente puede afectar ambos bandos. |
| `Assets/_Game/Scripts/Combat/AttackDefinition.cs`, `AttackHitbox.cs`, `DamageReceiver.cs`, `CombatProjectile.cs` | Comparten el filtro. El sable transporta tipo y posición de origen. |
| `Assets/_Game/Scripts/Combat/LuffyDefense.cs`, `ElasticAirKick.cs` | Enrutan el sable al bloqueo de espada existente e identifican la patada elástica para la reacción del enemigo. |
| `Assets/_Game/Animations/PirateSwordsman` | Ocho clips y un Animator exclusivamente del espadachín. El corte ascendente queda disponible como clip. |
| `Assets/_Game/Prefabs/PirateSwordsman.prefab`, `Assets/_Game/Scenes/PrototypeMovement.unity` | Prefab reutilizable e instancia en la segunda cubierta. |
| `Assets/_Game/Tests/EditMode/SwordsmanRulesTests.cs`, `Assets/_Game/Tests/PlayMode/LuffyMovementTests.cs` | Pruebas de filtros, estados, sable, defensa y derrota. |

Se conservaron los PNG, los metadatos existentes y el motor, la cámara, los clips, los combos y los controles de Luffy. Los recursos nuevos incluyen sus `.meta`.

## 3. Estados y parámetros

- **Idle → Chase → Attack.** El espadachín detecta a Luffy en un radio de 5 unidades con línea de visión. Se orienta y camina a 2,35 u/s. Sondea el suelo delante del cuerpo y se detiene en bordes y obstáculos. No calcula rutas ni cruza huecos saltando.
- **Attack.** Distancia horizontal de inicio 1,13 y tolerancia vertical 0,65. El corte dura 0,60 s, con los cuadros tercero y cuarto activos y 0,70 s de recuperación. Aplica 18 de daño por golpe. La guardia frontal usa el coste y la reducción de espada de LUFFY-004C.
- **Hit / Knockback / Knockdown.** La vida inicial es 85. Los puños causan tambaleo, el remate frontal desplaza y el barrido derriba. AirKick puede derribar según `Elastic Kick Knocks Down`. El daño durante Knockdown o GetUp baja vida sin reiniciar el temporizador.
- **GetUp.** Tras 0,40 s de caída y 0,45 s tendido, se levanta en 0,40 s si conserva vida.
- **Defeated.** A cero de vida cancela el corte y la persecución. Reproduce la caída, espera 2 s tras terminar y asentarse, se desvanece en 0,50 s y se elimina. El evento `DefeatedOnGround(Vector2)` se emite una vez con el punto de suelo para futuras recompensas independientes. No se generan objetos todavía.

Los valores se configuran en el prefab mediante `PirateSwordsman`, `SwordsmanMotor` y `SwordsmanSword`. Los actores se atraviesan físicamente en este prototipo para que el espadachín no obstruya el movimiento de Luffy. El enemigo sigue colisionando con la geometría.

## 4. Validación manual

1. Abre `PrototypeMovement` y pulsa **Play**. Cruza el primer hueco hacia la segunda cubierta. Acércate al espadachín, observa la persecución y aléjate para probar el alcance. Si queda al otro lado de un hueco, comprueba que se detiene en el borde.
2. Mantén **Shift** mirando al enemigo. Comprueba que un golpe cause daño parcial y consuma 25 de resistencia. Suelta Shift y compara con el corte directo.
3. Prueba **J**, **JJK** y **JKK** de cerca. Deben verse tambaleo, retroceso y caída con recuperación. Prueba **K** en el aire sobre el espadachín para comprobar el derribo elástico.
4. Sigue atacando hasta derrotarlo. Comprueba que caiga, permanezca tendido y desaparezca gradualmente. Para ver la interacción con balas, acerca al espadachín a la primera cubierta en Play, quita temporalmente los colliders de los otros objetivos elegibles si hace falta y refleja una bala **F8** desde guardia frontal.
5. Revisa el ajuste visual de las poses de sable, caída y reincorporación en Game.

## 5. Pruebas y pendientes

- Unity 6000.6.7f1 ejecutó las suites completas en una copia temporal con los archivos entregados. **63/63 EditMode y 45/45 PlayMode**, sin errores de compilación C#.
- Se verificaron detección, orientación, persecución, detención en un borde, ventana y frecuencia de ataque, bloqueo frontal con resistencia, remates, derribo y recuperación, derrota, opacidad progresiva y señal de recompensa única. El sable ignoró a su propio pirata y a otro pirata, y una bala reflejada dañó al espadachín. Pasaron las regresiones anteriores.
- Queda pendiente la revisión visual interactiva de los arcos de sable y la lectura de la silueta en movimiento. El corte ascendente aún no se selecciona por IA. La señal de derrota queda lista para el futuro sistema de carne y joyas.
