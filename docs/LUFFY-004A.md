# LUFFY-004A — Ataques normales y combos libres

## 1. Auditoría

El proyecto usa Unity 6000.6.7f1 y el controlador existente de Luffy en `PrototypeMovement`. El mapa `Player` ya tenía la acción `Attack`. Se añadió J a esa acción y K a la nueva acción `Kick`. Se conservaron las asignaciones previas.

Los 21 PNG del usuario tienen fondo transparente. PunchA, PunchB y Kick miden 320 × 384 y dejan 30 filas bajo los pies. Sweep mide 512 × 384 y deja unas 32–33 filas. AirKick usa 512 × 384 y deja entre 27 y 94 filas. Los sprites terrestres se importaron como Sprite Single, Bilinear, 192 PPU y sin compresión, con pivote centrado y anclado verticalmente a la base visible. AirKick conserva un pivote vertical común para respetar el movimiento dibujado entre cuadros. La extensión de la pierna es principalmente frontal y la silueta cambia de altura dentro del lienzo. Conviene revisar la legibilidad de esta pose provisional como patada descendente. Se conservaron los PNG.

## 2. Arquitectura y archivos

| Archivo | Responsabilidad |
| --- | --- |
| `Assets/Settings/InputSystem_Actions.inputactions` | Añade las asignaciones J y K. |
| `Assets/_Game/Scripts/Combat/LuffyAttackInput.cs` | Escucha las dos acciones del Input System. |
| `Assets/_Game/Scripts/Combat/ComboSequence.cs` | Resuelve el remate, la caducidad del encadenamiento y la cola de entrada. |
| `Assets/_Game/Scripts/Combat/AttackDefinition.cs` | Define duración, ventana activa, caja, daño, empuje y reacción. |
| `Assets/_Game/Scripts/Combat/LuffyCombat.cs` | Coordina selección, temporización, orientación y patada aérea. |
| `Assets/_Game/Scripts/Combat/AttackHitbox.cs` | Consulta una caja de física 2D durante la ventana activa y registra cada receptor una vez por golpe. |
| `Assets/_Game/Scripts/Combat/DamageReceiver.cs`, `TrainingTarget.cs` | Contrato para recibir impactos y objetivo de entrenamiento con salud, desplazamiento y reacciones visibles. |
| `Assets/_Game/Scripts/Player/LuffyAnimation.cs` y el controlador existente | Reproducen las cinco poses nuevas y retoman el estado de locomoción. |
| `Assets/_Game/Animations/Luffy/Luffy_Attack_*.anim` | Cinco clips no cíclicos sobre el hijo Visual. |
| `Assets/_Game/Scenes/PrototypeMovement.unity` | Integra el combate en el Luffy existente y agrega un objetivo de entrenamiento en la primera cubierta. |
| `Assets/_Game/Tests/EditMode/NormalCombatTests.cs`, `Assets/_Game/Tests/PlayMode/LuffyMovementTests.cs` | Pruebas unitarias e integración en la escena. |
| `docs/LUFFY-004A.md` | Auditoría, controles y validación. |

Los scripts y clips nuevos tienen sus `.meta`. Se incluyeron los metadatos de importación de las carpetas y los 21 sprites de Combat. El collider físico de Luffy se mantiene separado de las cajas de golpe. El motor conserva la velocidad y la gravedad. La cámara, las plataformas y las reglas de reaparición se conservan.

## 3. Controles, tiempos y reacciones

- **J** inicia un puñetazo en el suelo. Los puñetazos alternan PunchA y PunchB.
- **K** inicia una patada en el suelo. En el aire ejecuta una sola vez AirKick con una caja debajo de Luffy. El aterrizaje rearma la patada aérea. No hay coste de energía.
- Cualquier secuencia terrestre de tres pulsaciones J/K es válida. La ventana de **0,55 s** se mide entre inicios de golpes. La cola conserva la última pulsación hasta **0,12 s** mientras se completa el ataque anterior. Se puede pulsar ligeramente antes del final para enlazar.
- El puñetazo dura **0,20 s** y la patada, el barrido y la patada aérea duran **0,30 s** por defecto. El Inspector de `LuffyCombat` permite modificar los tiempos, alcance, ventanas de impacto, daño, empuje y reacción. El golpe fija su orientación para que el sprite y la caja coincidan durante toda la animación.
- Ventana activa por defecto: tercer cuadro de PunchA, PunchB y Kick, cuadros 3–4 de Sweep y cuadros 2–3 de AirKick. Un receptor con varios colliders recibe un impacto por ataque.
- El movimiento sigue usando los controles habituales. Mantener el agachado retrasa la ejecución de una entrada terrestre hasta que Luffy se incorpore, mientras siga siendo válida en la cola.

| Secuencia | Remate |
| --- | --- |
| J → J → J | Puño, tambaleo y retroceso corto. |
| J → J → K | Patada frontal con alejamiento. |
| J → K → J | Puño con tambaleo prolongado. |
| J → K → K | Barrido con derribo. |
| K → J → J, K → K → J | Puño. El último J tras K prolonga el tambaleo. |
| K → J → K | Patada frontal con alejamiento. |
| K → K → K | Barrido con derribo. |

## 4. Verificación manual

1. Abre `PrototypeMovement`, pulsa **Play** y acércate al objetivo azul de la primera cubierta. Pulsa **J** una vez y espera a ver el tambaleo amarillo. Pulsa **K** para verificar la patada normal.
2. Ejecuta las cuatro secuencias de ejemplo. Acércate de nuevo cuando el objetivo se desplace. La patada frontal lo desplaza más y cambia a naranja. El barrido lo inclina horizontalmente y cambia a rojo. Observa que el puño tras una patada conserva el tambaleo durante más tiempo.
3. Pasa al otro lado del objetivo, mira hacia él y repite un golpe. Observa el cambio de orientación y empuje. Espera más de 0,55 s entre dos ataques para comprobar el reinicio.
4. Salta junto al objetivo y pulsa **K** cuando quede debajo. Intenta repetir K antes de aterrizar. Al volver al suelo, salta y comprueba que vuelva a estar disponible.
5. Comprueba en Game el alineado de los pies y la lectura de la pose provisional de AirKick. El acabado visual interactivo queda pendiente.

## 5. Resultados

- Unity 6000.6.7f1 ejecutó las suites completas en una copia temporal. **43/43 casos EditMode y 21/21 PlayMode** aprobados, sin errores C# ni excepciones de juego en los registros de las pruebas.
- EditMode verificó las ocho secuencias, el reinicio por tiempo, la cola, las asignaciones y la duración e importación de los cinco clips. PlayMode verificó ambos sentidos de golpe, ventanas, impactos únicos, las cuatro secuencias de ejemplo con el objetivo real y AirKick con rearme al aterrizar. Se aprobaron las regresiones de B-01 y LUFFY-001 a LUFFY-003.

El objetivo de entrenamiento forma parte de este prototipo. Las reacciones definitivas de enemigos y las técnicas especiales quedan para tareas posteriores.
