# LUFFY-006B — PirateBrawler

## Integración

`PrototypeMovement` contiene un `PirateBrawler` con ID `prototype.central-deck.brawler.01`. Desde LUFFY-006B.2 aparece en la cubierta lejana en **x = 28,00** e **y = −0,12**. Conserva el ID y comparte el coordinador de los tres espadachines. El anclaje deja espacio para combatir en cubierta y probar dos saltos consecutivos.

`EncounterPirate` conserva en un solo lugar la salud, el alta por ID, el registro de daño y el regreso de supervivientes. `SwordsmanEncounter` acepta ambos arquetipos y usa la cola existente de un atacante activo, con un intervalo de 0,22 s entre permisos. El corpulento libera el permiso al terminar o interrumpir un ataque. La recuperación posterior permite que otro miembro ataque. Los colliders de los miembros ignoran el contacto entre sí.

El corpulento reutiliza `SwordsmanMotor` y `SwordsmanJumpPlanner` para consultar suelo, bordes, obstáculos y arcos con apoyo suficiente para el ancho del cuerpo. Si Luffy se retira a una plataforma inferior, el planificador exige un aterrizaje más bajo para ese salto. `AttackHitbox` filtra bandos y registra un contacto por objetivo y ataque. La entrega `PiratePunch` pasa por la defensa frontal de puño existente. Si golpea sin bloqueo, añade un empuje horizontal breve a la velocidad de Luffy. El segundo golpe prolonga el retroceso y la indicación de daño.

Tras perder una vida, el encuentro reposiciona al corpulento vivo sin restablecer su salud. La derrota queda registrada en `RunProgress`. La recarga de escena tras Game Over y R crea una instancia nueva con salud inicial. `DefeatedOnGround` ofrece el punto de integración de futuras recompensas cuando termina Death y el cuerpo está apoyado. Después espera 2 s y se desvanece en 0,5 s.

## Prefab y estadísticas

El prefab usa escala `(1, 1, 1)`, `Rigidbody2D` dinámico con colisión continua y rotación congelada, y `BoxCollider2D` de **1,25 × 2,00** con centro vertical a −0,02. El salto usa 9,15 unidades/s de velocidad inicial y admite plataformas con hasta 1,65 unidades de desnivel ascendente si el arco y el aterrizaje están libres.

| Parámetro | Espadachín | Corpulento |
| --- | ---: | ---: |
| Salud máxima | 85 | 320 |
| Velocidad horizontal | 2,35 | 1,7625 |
| Daño por ataque | 18 | 22,5 (A) / 27 (B) |
| Detección | 5 | 4,5 a la misma altura y 7 entre alturas |
| Distancia para comenzar un ataque | 1,13 | 1,32 (A) / 1,58 (B) |
| Preparación | 0,20 s | 0,28 s (A) / 0,45 s (B) |
| Ventana de impacto | 0,20–0,40 s | 0,28–0,40 s (A) / 0,45–0,67 s (B) |
| Caja de impacto | 1,12 × 0,75 | 1,18 × 0,90 (A) / 1,52 × 1,05 (B) |
| Empuje horizontal nominal | 0 | 0,52 (A) / 0,94 (B) |
| Recuperación después del clip | 0,70 s | 0,34 s (A) / 0,53 s (B) |

El Inspector expone ambos ataques como `AttackDefinition`. El corpulento recibe daño durante Hit, Knockdown y GetUp. Aplica el 65 % de la duración de tambaleo y el 55 % del empuje recibido. Conserva el derribo por reacción explícita o AirKick elástico y se levanta antes que el espadachín.

## Estados y animación

| Estado | Clip y comportamiento |
| --- | --- |
| Idle, Approach | Idle en bucle. Approach detiene al pirata a distancia de golpe mientras solicita turno. |
| Chase | Walk en bucle al avanzar con apoyo. |
| AttackA, AttackB | PunchA o PunchB. La orientación queda fija desde la preparación. A corta distancia alterna ambos puñetazos. A mayor distancia usa B. |
| Recovery | Conserva la última pose del puñetazo con la hitbox cerrada. |
| Hit, Knockdown, GetUp | Clips homónimos. Un golpe que interrumpe un ataque libera el permiso y cierra su hitbox. |
| Jump, Fall, Land | Clips homónimos. El cuerpo físico impulsa el salto y determina cuándo desciende y aterriza. |
| Defeated | Death, seguido de espera en la pose final y desvanecimiento. |

El controlador utiliza estados de `Base Layer` gobernados directamente por `BrawlerPresentation`. Usa tiempo fijo y velocidad de reproducción ajustada a la duración de los estados cuando procede. Los clips de puñetazo duran 0,64 y 0,98 s. Los dibujos activos son PunchA_04 y PunchB_04–05.

### Sprites

Los 66 PNG son de 512 × 384. Sus importadores usan Single, 100 PPU, alfa, filtro Point y compresión desactivada. Los pivotes ajustan la línea de apoyo visible a −1,02 unidades respecto al origen del prefab. Se conserva el centro horizontal del lienzo, incluida la extensión del brazo. El tamaño visible de Idle_01 es aproximadamente 1,76 × 1,80 unidades. La silueta es marcadamente más ancha que Luffy. La diferencia de altura es más moderada con los dibujos disponibles a 100 PPU.

En la hoja de referencia se aprecia un cambio brusco entre la pose tendida y la primera pose incorporada de GetUp. Death cambia de una pose erguida a una tendida entre los fotogramas 3 y 4. PunchB presenta un arco blanco de golpe y los dibujos de Walk tienen un perfil más estrecho que Idle. La continuidad de esas poses y el contacto aparente al caminar requieren revisión en Game View.

## Archivos

| Ruta bajo `Assets/_Game` | Cambio |
| --- | --- |
| `Prefabs/PirateBrawler.prefab` | Prefab independiente que reutiliza los componentes de movimiento y hitbox. |
| `Art/Characters/PirateBrawler/` | PNG suministrados y ajustes de importación por sprite. |
| `Animations/PirateBrawler/` | Once clips y controlador del corpulento. |
| `Scripts/Enemies/EncounterPirate.cs`, `PirateBrawler.cs`, `BrawlerPresentation.cs` | Base compartida, IA del corpulento y presentación. |
| `Scripts/Enemies/PirateSwordsman.cs`, `SwordsmanEncounter.cs`, `SwordsmanJumpPlanner.cs` | Base compartida, coordinación de los dos arquetipos y opción de exigir un aterrizaje descendente. |
| `Scripts/Combat/AttackDefinition.cs`, `LuffyDefense.cs`, `Scripts/Player/LuffyMotor.cs` | Entrega, defensa y retroceso de los puñetazos del corpulento. |
| `Scenes/PrototypeMovement.unity` | Una instancia y su vínculo al coordinador de la cubierta. |
| `Tests/EditMode/BrawlerAssetTests.cs`, `Tests/PlayMode/LuffyMovementTests.cs` | Pruebas de importación, configuración, combate, salto, derrota y restauración. |

## Validación original de LUFFY-006B

Para la ubicación actual, sigue el procedimiento de LUFFY-006B.2 al final de esta página.

1. Abre `PrototypeMovement` en Unity 6000.6.7f1 y entra en Play. Cruza el primer hueco y comprueba los tres espadachines. Sube por la plataforma baja hasta la intermedia para encontrar al corpulento.
2. Acércate desde ambos lados. Retrocede durante las preparaciones y bloquea de frente con Shift. Observa la extensión del brazo, el contacto, el retroceso y el tiempo de respuesta después de A y B.
3. Salta desde la plataforma intermedia al borde izquierdo de la plataforma superior. Comprueba que el pirata despega y aterriza. Haz que te siga hacia la plataforma baja y observa cómo se detiene ante un hueco sin destino seguro. Revisa ambas orientaciones, el apoyo de Idle y Walk y la continuidad de Jump, Fall y Land.
4. Prueba J, K, el combo completo, el barrido, AirKick y una bala reflejada. Comprueba Hit, Knockdown, GetUp y el apoyo de la última pose de Death. Observa los 2 s de espera y 0,5 s de fade.
5. Pierde una vida con el corpulento herido y comprueba su salud y anclaje. Derrótalo antes de perder otra vida y verifica que continúa eliminado. Tras Game Over pulsa R y verifica que vuelve una sola instancia con 191,25 HP.

## Resultados originales de LUFFY-006B

Las suites se ejecutaron en una copia temporal del proyecto con Unity 6000.6.7f1. **93/93 EditMode y 63/63 PlayMode.**

- EditMode comprueba las relaciones de estadísticas, el prefab, las 66 referencias de sprites, el modo de importación, los pivotes y los instantes de apertura y cierre de ambos golpes en sus clips.
- PlayMode comprueba el salto desde el punto de aparición, la persecución y el límite de un hueco sin destino, ambos puñetazos, el bloqueo frontal, el retroceso, el turno compartido y la ausencia de daño aliado. También comprueba el combo J/K/K, el derribo, la bala reflejada, la señal de derrota, el desvanecimiento y la persistencia y restauración de la instancia en el ciclo completo de tres vidas. Pasaron las regresiones existentes.
- Queda pendiente la revisión interactiva de fluidez, apoyo y lectura de golpes en Game View. La captura del editor no pudo activarse desde esta sesión.

## LUFFY-006B.1 — Detección y navegación

La detección anterior ya calculaba distancia en las dos direcciones. Además exigía que Luffy estuviera dentro del radio de 9 unidades centrado en el encuentro de espadachines. Ese segundo círculo recortaba la detección del corpulento, especialmente a la derecha de su punto de aparición. Ahora el corpulento usa su radio local configurable de 4,5 unidades. La cola de turnos sigue siendo común y los espadachines conservan su zona de activación.

La lógica anterior probaba un arco desde la posición actual y solo en el sentido de Luffy. El planificador rechazaba desplazamientos horizontales menores a 0,5 unidades y el motor consultaba obstáculos con un rayo a la altura del centro del cuerpo. Una plataforma podía tapar el arco o golpear la parte alta del collider mientras el motor seguía ordenando caminar hacia ella. La traza del caso bajo un voladizo también mostró que un arco proyectado con una caja más estrecha podía rozar una esquina y detener el Rigidbody2D en el despegue.

- La orientación conserva una zona muerta de 0,15 unidades. El golpe requiere visibilidad y utiliza la orientación fijada al iniciarse, incluso si Luffy cruza por detrás durante la preparación.
- Cuando cambia la altura de los pies, el corpulento busca despegues a ambos lados de su posición. Para llegar a un despegue exige apoyo continuo y paso libre para el collider. Valida el arco con la altura completa de la cabeza y un margen lateral de 0,03 unidades por lado. Exige un aterrizaje apoyado que acerque la altura a Luffy, lo que permite encadenar plataformas intermedias.
- El motor aplica un barrido del volumen del cuerpo al avanzar hacia un objetivo o un despegue. La búsqueda evalúa posiciones de despegue separadas por 0,125 unidades para encontrar pasos estrechos. El plan se comprueba de nuevo al llegar al despegue. Si no encuentra ruta, espera y vuelve a evaluar cada 0,25 s o cuando se mueve el objetivo. Para un salto entre superficies del mismo nivel exige avance horizontal desde la posición actual.
- El punto de aparición sigue sobre la plataforma intermedia. Su superficie está a **y = 0,45** y la base del collider aparece cerca de **y = 0,46**, con la misma línea de apoyo de los sprites. El movimiento y el despegue se aplican por velocidad del Rigidbody2D.

### Comprobación manual de la corrección

Estos pasos corresponden al anclaje de LUFFY-006B.1. La ruta de prueba actual está en la cubierta lejana.

1. En `PrototypeMovement`, llega a la plataforma intermedia y acércate desde ambos lados. Cruza por delante y por detrás mientras el corpulento está caminando. Comprueba que gira al cambiar de lado y que conserva la orientación con desplazamientos pequeños junto a su centro.
2. Llévalo hacia la cubierta inferior y sube a la plataforma baja por un borde libre. Comprueba que busca un despegue, salta y vuelve a perseguir al aterrizar. Repite al subir a la intermedia y al bajar al nivel previo.
3. Ponte arriba mientras el corpulento queda junto a un tramo sólido que corta el arco. Comprueba que busca espacio por un lado o se detiene si el arco no está libre. Vuelve a una superficie alcanzable y comprueba que reanuda la persecución.
4. Haz que se acerque a un hueco sin superficie de destino. Comprueba que se detiene en el borde. Derríbalo y retírate al otro lado de su posición para comprobar que vuelve a perseguir al levantarse.

### Resultados de LUFFY-006B.1

Unity 6000.6.7f1 ejecutó las suites completas en una copia temporal del proyecto. **93/93 EditMode y 67/67 PlayMode**, incluidas las regresiones de LUFFY-006A y LUFFY-006B. Las pruebas nuevas cubren la detección y el giro desde ambos lados, la recuperación tras daño, la persecución fuera del círculo de los espadachines, la ruta de dos saltos desde abajo de un voladizo, el descenso, la espera ante un destino inalcanzable y la reanudación cuando Luffy vuelve a una superficie accesible. La prueba del punto de aparición también verifica el contacto con la plataforma sin penetración apreciable.

La comprobación manual en Game View queda pendiente.

## LUFFY-006B.2 — Diagnóstico previo

Se reprodujo el problema en PlayMode con la geometría real de `PrototypeMovement` y el prefab de LUFFY-006B.1. Con el corpulento en la cubierta central en x = 21,10, directamente bajo Luffy en la plataforma superior, permaneció en Idle y no saltó. Entre la cubierta y esa plataforma hay 2,40 unidades de desnivel. El planificador admite hasta 1,65 por salto. La plataforma intermedia queda a la izquierda y su cara inferior está 1,37 unidades por encima de la cubierta, por debajo de las 2,00 unidades que necesita el collider para pasar por debajo. Por la derecha, la plataforma superior termina donde acaba la cubierta, sin un tramo libre para preparar el salto alrededor del borde.

Desde la parte abierta de la cubierta en x = 11,60, adelantando a Luffy una plataforma por vez, el mismo prefab aterrizó en las tres alturas sucesivas (−0,35, 0,45 y 1,25) con tres saltos. La fuerza existente basta para escalones de 0,80 unidades. Si Luffy avanza directamente de la plataforma baja a la superior mientras el corpulento permanece cerca de x = 15, el radio anterior de 4,5 unidades corta la persecución antes de que pueda usar el escalón intermedio. El plan anterior también tomaba los pies en el aire como destino, lo que podía invalidar un despegue mientras Luffy saltaba.

### Cambios y configuración

- `PirateBrawler` conserva el radio de 4,5 unidades a la misma altura y admite 7 unidades entre superficies con más de 0,45 unidades de desnivel. Mientras Luffy está en el aire, conserva como referencia el último suelo de Luffy. Al aterrizar vuelve a evaluar la ruta. Si aún no encuentra un arco, puede acercarse por suelo firme hasta un despegue que entre en el alcance del planificador.
- Conserva gravedad 2, velocidad inicial de salto de 9,15 unidades/s, alcance horizontal de búsqueda de 3,60, desnivel máximo ascendente de 1,65 y descendente de 1,00. Conserva el collider de 1,25 × 2,00 y la escala visual a 100 PPU.
- El prefab configura 320 HP. El espadachín conserva 85 HP. El corpulento registra el daño recibido con el mismo ID y se restaura con 320 HP tras Game Over y R.
- En la cubierta lejana se agregaron dos plataformas sólidas de 2,40 unidades de ancho, con superficies a **y = −0,30** y **y = 0,68**. Sus centros están en **x = 30,90** y **x = 34,00**. La cubierta original queda a **y = −1,15**. La cara inferior del escalón superior queda a y = 0,56 para que Luffy pueda volver desde el límite derecho bajo la plataforma. La separación respecto del encuentro de la cubierta central permite combatir al corpulento por separado.

### Comprobación manual en Game View

1. Carga `PrototypeMovement` y avanza hasta la cubierta lejana. Desde la plataforma superior original puedes cruzar el hueco hacia esa cubierta. El corpulento comienza a la izquierda de las dos plataformas nuevas, sobre el tramo plano.
2. Acércate por un lado, cruza por encima y aterriza detrás de él. Comprueba el cambio de dirección. Mantén el combate en la cubierta lejana para probar sus dos puñetazos por separado.
3. Desde el tramo plano, sube por el lado izquierdo a la plataforma de x = 30,90 y luego a la de x = 34,00. Quédate sobre la segunda mientras el corpulento aún está abajo. Observa que usa la primera como escalón, aterriza arriba y reanuda la persecución. Regresa a la izquierda por el escalón inferior y después a cubierta.
4. Como comprobación de un destino inaccesible, coloca al corpulento en Play sobre la cubierta central, en x ≈ 21,1 e y ≈ −0,12, y deja a Luffy en la plataforma superior original. Comprueba que el corpulento permanece apoyado y evita saltos repetidos contra el voladizo.

La búsqueda es local y cada arco debe progresar hacia la altura de Luffy. En geometrías como el bolsillo bajo la plataforma superior original, espera si ninguna salida local respeta el espacio del collider. La revisión manual en Game View queda pendiente.

### Resultados de LUFFY-006B.2

Unity 6000.6.7f1 ejecutó las suites completas en una copia temporal. **93/93 EditMode y 68/68 PlayMode**. En la escena real, las pruebas verificaron dos saltos consecutivos desde el punto de aparición, ataque después de aterrizar, descenso de vuelta a cubierta, espera bajo la plataforma original y salida del límite derecho de Luffy. También comprobaron que el corpulento conserva 300 y 285 HP tras las dos primeras derrotas de Luffy, respectivamente, y reaparece una sola vez con 320 HP después de Game Over y R.

## LUFFY-006B.3 — Auditoría de combate

Antes del ajuste, PunchA abría su hitbox a los 0,40 s y PunchB a los 0,65 s. Desde el inicio de un golpe hasta el siguiente, en solitario y con Luffy todavía en alcance, transcurrían al menos 1,18 s para A y 1,84 s para B, más la actualización de IA al salir de Recovery. El intervalo compartido de 0,22 s empieza al liberar el turno al final del clip y transcurre en paralelo con la recuperación. Por eso la mayor pausa en solitario venía de la duración del ataque y de Recovery.

El ataque se decidía cada paso de física con apoyo, línea de visión y Luffy dentro de 1,32 unidades para A o 1,58 para B, con tolerancia vertical de 0,55. Una vez obtenido el turno, cualquier J durante la preparación aplicaba sus 8 puntos de daño, cambiaba el estado a Hit y liberaba el turno. Reducir la duración de Hit con el multiplicador de tambaleo no evitaba esa cancelación. J conecta a los 0,10 s y K a los 0,15 s, lo que explica que una cadena rápida pudiera cancelar los golpes antes de que abrieran la hitbox.

### Balance aplicado

Se ajustaron los fotogramas de preparación de PunchA y PunchB. La ventana activa y los tiempos entre fotogramas después de abrir la hitbox conservan su duración. Al completar Recovery, la IA vuelve a buscar un ataque en el mismo paso de física. La cola sigue limitando a un atacante activo y mantiene 0,22 s entre turnos.

| Parámetro configurable | PunchA | PunchB |
| --- | ---: | ---: |
| Preparación | 0,28 s | 0,45 s |
| Ventana de impacto | 0,28–0,40 s | 0,45–0,67 s |
| Duración del clip | 0,64 s | 0,98 s |
| Recuperación después del clip | 0,34 s | 0,53 s |
| Inicio a inicio en solitario, sin interrupciones | 0,98 s | 1,51 s |
| Alcance de inicio | 1,32 | 1,58 |
| Daño | 22,5 | 27 |

Durante la preparación, cada ataque puede resistir una sola reacción Stagger de hasta **8 puntos de daño**. El corpulento pierde la salud correspondiente y muestra un tinte breve de impacto. Un segundo golpe leve, un golpe por encima del umbral, un Knockback o un derribo válido interrumpen y liberan el turno. Fuera de la preparación se aplican las reacciones habituales. El umbral es configurable en el componente. La salud máxima sigue en 320 HP.

### Comprobación manual en Game View

1. En la cubierta lejana, ponte a distancia de PunchA y alterna entre defender con Shift y retroceder durante la preparación. Observa el contacto con el puño extendido y aprovecha Recovery para contraatacar.
2. Acércate a la distancia exterior para que el primer ataque sea PunchB. Golpea una vez con J durante su preparación. Comprueba la reacción visual y que el golpe continúa. Repite con K o un barrido para comprobar la interrupción.
3. Permanece dentro del alcance y alterna J, K, defensa y esquiva. Comprueba que los golpes de Luffy conservan su ritmo y que el corpulento consigue responder sin encadenar ataques durante la recuperación.

### Resultados de LUFFY-006B.3

Unity 6000.6.7f1 ejecutó las suites completas en una copia temporal. **94/94 EditMode y 70/70 PlayMode**. Se verificaron las ventanas de ambos puñetazos y los fotogramas activos, las recuperaciones en combate, el bloqueo frontal con Shift, los turnos compartidos, un solo impacto por ataque, la reacción visual al resistir un J y las interrupciones por un segundo golpe leve, K y derribo. Pasaron las regresiones de movilidad, plataformas, persistencia y Game Over.

Queda pendiente evaluar manualmente la anticipación y la dificultad en Game View.

## LUFFY-006B.4 — GetUp y Death

### Diagnóstico de los dibujos

Se revisaron los seis PNG de cada grupo, sus importadores y los clips. Cada archivo de ambos grupos tiene contenido distinto. Los clips repetían su último dibujo para sostenerlo. Los pivotes ya colocaban el centro del lienzo en x = 256 px y el borde visible inferior a −1,02 unidades respecto al origen, en la línea de la base física. Los saltos más visibles coincidían con cambios importantes de postura en los dibujos.

| Tramo | Cambio visible en el arte original |
| --- | --- |
| GetUp_01 → GetUp_02 | La silueta pasa de 70 a 110 px de alto. El cuerpo tiende a girar de costado y las manos aparecen ya plantadas al frente. |
| GetUp_02 → GetUp_03 | La silueta pasa de 110 a 144 px. Los brazos pasan del apoyo a acompañar un torso ya levantado. |
| GetUp_06 → Idle_01 | La silueta pasa de 152 a 180 px. Cambian la inclinación del torso, la altura de los hombros y la carga sobre los pies. |
| Death_03 → Death_04 | La silueta baja de 160 a 94 px. Las piernas dejan de sostener el cuerpo y el brazo ya aparece extendido sobre la cubierta. |
| Death_05 → Death_06 | La silueta baja de 96 a 74 px al pasar de apoyo parcial al reposo sobre el hombro. |

### Ajustes aplicados

- **GetUp conserva 0,32 s.** `Knockdown_03` a los 0,04 s hace de puente entre el cuerpo tendido y las manos de `GetUp_02`. Tras los seis dibujos de GetUp, `Hit_04` a los 0,25 s enlaza la incorporación con `Idle_01` a los 0,29 s. La transición a Idle reutiliza ese último dibujo al comenzar su bucle.
- **Death conserva 0,55 s desde una pose erguida.** Empieza con `Hit_05`, baja a `Knockdown_02` a los 0,22 s y apoya las manos con `GetUp_02` a los 0,29 s. El contacto de `Death_04` llega a los 0,35 s y `Death_06` aparece a los 0,49 s.
- Al recibir un golpe letal durante Knockdown o GetUp, la presentación entra por la parte agachada o tendida de Death según la pose previa. Al terminar el tramo y confirmar el apoyo, congela `Death_06` como reposo definitivo. Desde ese momento conserva los **2 s** tendido y los **0,5 s** de fade.
- Se conservaron los PNG y sus pivotes. Los clips cambian solo el sprite, con 100 PPU y escala uniforme. El cuerpo físico y los colliders conservan su configuración.

Para conseguir continuidad dibujada completa, quedan pendientes tres poses. Entre `GetUp_01` y `GetUp_02`, dibujar el giro del torso con un antebrazo aún apoyado y la primera rodilla recogida. Entre `GetUp_06` e `Idle_01`, dibujar el momento en que termina de extender las piernas y centra el peso sobre ambos pies. Entre `Death_03` y `Death_04`, dibujar la rodilla cediendo y el brazo buscando el primer contacto lateral, con el torso todavía por encima de la cubierta.

| Archivo bajo `Assets/_Game` | Cambio |
| --- | --- |
| `Animations/PirateBrawler/GetUp.anim`, `Death.anim` | Orden, poses de enlace y tiempos de los fotogramas. |
| `Scripts/Enemies/BrawlerPresentation.cs`, `PirateBrawler.cs` | Entrada a Death según la postura previa y pose definitiva al asentarse. |
| `Tests/EditMode/BrawlerAssetTests.cs`, `Tests/PlayMode/LuffyMovementTests.cs` | Secuencias, apoyo, escala y derrota desde distintas posturas. |

### Diferencia entre los conteos de EditMode

Los XML de LUFFY-006B.3 y LUFFY-006A.1 muestran que cuatro casos parametrizados de `SwordImpactCoversOnlyTheTwoActiveFrames`, construidos con una definición sintética, se sustituyeron por `SwordImpactMatchesTheTwoActiveFramesOfThePrefabClip`, que comprueba el prefab y el clip reales. Ese cambio explica el paso de **94** a **91** pruebas.

### Revisión en Game View

1. En `PrototypeMovement`, ve a la cubierta lejana y derriba al corpulento con un barrido. Observa el apoyo de brazos, el desplazamiento del peso hacia los pies y el enlace a Idle. Repite mirando hacia ambos lados.
2. Derrótalo de pie y después, en otro intento, mientras está tendido o se incorpora. Comprueba que el golpe letal cancela el ataque, que el cuerpo permanece en la cubierta y que la pose final queda fija hasta el fade.
3. Si observas un salto de postura, pausa Play y recorre el clip fotograma a fotograma para localizar el par. Compara los puntos de apoyo con las poses pendientes descritas arriba.

### Resultados de LUFFY-006B.4

Unity 6000.6.7f1 ejecutó las suites completas en una copia temporal. **93/93 EditMode y 76/76 PlayMode**. EditMode verificó las dos secuencias, sus tiempos, la escala, el punto de apoyo y el uso exclusivo de curvas de sprite. PlayMode verificó Knockdown → GetUp → Idle, Hit → Death → reposo definitivo, derrota con el pirata ya tendido, la espera de 2 s, el fade de 0,5 s y las regresiones de combate, persistencia y Game Over.

La revisión visual manual en Game View queda pendiente.
