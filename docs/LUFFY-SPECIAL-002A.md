# LUFFY-SPECIAL-002A — Diseño de Gomu Gomu Gatling Gun

## Estado actual

`LuffyGatlingGun` ya ejecuta el especial en `GatlingCombatPreview` y `BazookaCombatPreview`. `GatlingPreview` muestra fase, golpe, brazo y progreso. En extensión e impacto dibuja el rectángulo del área lógica en la cámara. El cuerpo sigue usando la animación normal de Luffy. La integración por capas de Pistol está presente en ambas escenas y solo se activa durante Pistol. [Combate](../Assets/_Game/Scripts/Combat/LuffyGatlingGun.cs) · [Vista esquemática](../Assets/_Game/Scripts/Player/GatlingPreview.cs)

| Parámetro | Valor y comportamiento |
| --- | --- |
| Entrada y aceptación | **I** encola el intento. El siguiente paso de física comprueba perfil, motor activo, suelo, ausencia de guardia solicitada y de agachado o petición de agachado, permiso, disponibilidad del especial y propiedad exclusiva del ataque. |
| Coste y enfriamiento | **35 PE y 4 s** a partir del lanzamiento aceptado, mediante el sistema de especiales existente. |
| Duración | **1,20 s** nominales. Preparación de 0,16 s, ocho ciclos de extensión de 0,06 s e impacto de 0,04 s, y recuperación de 0,24 s. |
| Área y daño | Rectángulo frontal entre **0,35 y 1,85 unidades** desde la raíz física, 0,55 unidades de alto, centrado a +0,20 unidades para el brazo izquierdo y +0,04 para el derecho. Cada golpe válido entrega **5 HP**, sin empuje y con reacción `Stagger` de 0,10 s. |
| Orientación y movimiento | Captura `motor.FacingDirection` al aceptar. Mantiene ese sentido durante toda la ráfaga. La propiedad del especial bloquea el desplazamiento horizontal por entrada, el salto, el agachado y los ataques normales. |

`BeginAttack` reinicia el conjunto de receptores al entrar en cada Impact y `EndAttack` lo cierra al salir. Los dos muestreos de física de una ventana pueden encontrar al mismo receptor, pero este se registra una sola vez por golpe, incluso con varios colliders. Los ocho golpes válidos suman **40 HP por objetivo**. La prueba existente contra Alvida comprueba esa reducción. [Coste](../Assets/_Game/Scripts/Combat/SpecialPowerState.cs) · [Hitbox](../Assets/_Game/Scripts/Combat/AttackHitbox.cs) · [Pruebas](../Assets/_Game/Tests/PlayMode/LuffyGatlingTests.cs)

## Ocho impactos y exposiciones

Los tiempos son segundos de juego desde la aceptación, con el `Fixed Timestep` actual de 0,02 s. Cada frontera usa el reloj del paso de física en que entra la fase. El final del intervalo es exclusivo. Entre paréntesis figuran los dos instantes de muestreo esperados con ese paso. La posición del puño es la propuesta visual en unidades relativas a la raíz de física, donde `f` es el sentido fijado al aceptar. El área lógica aporta el borde frontal y la altura, y el arte aporta los anclajes de hombro y muñeca.

| Golpe | Inicio Windup | Impacto [inicio, fin) y muestras | Brazo | Pose del cuerpo | Extensión y centro del puño en Impact | Exposición |
| --- | ---: | --- | --- | --- | --- | --- |
| 1 | 0,16 | 0,22–0,26 (0,22 y 0,24) | Izquierdo | Hombro izquierdo al frente | Completa, (1,85 × f, +0,20) | G1 extensión / G1 impacto |
| 2 | 0,26 | 0,32–0,36 (0,32 y 0,34) | Derecho | Hombro derecho al frente | Completa, (1,85 × f, +0,04) | G2 extensión / G2 impacto |
| 3 | 0,36 | 0,42–0,46 (0,42 y 0,44) | Izquierdo | Hombro izquierdo al frente | Completa, (1,85 × f, +0,20) | G3 extensión / G3 impacto |
| 4 | 0,46 | 0,52–0,56 (0,52 y 0,54) | Derecho | Hombro derecho al frente | Completa, (1,85 × f, +0,04) | G4 extensión / G4 impacto |
| 5 | 0,56 | 0,62–0,66 (0,62 y 0,64) | Izquierdo | Hombro izquierdo al frente | Completa, (1,85 × f, +0,20) | G5 extensión / G5 impacto |
| 6 | 0,66 | 0,72–0,76 (0,72 y 0,74) | Derecho | Hombro derecho al frente | Completa, (1,85 × f, +0,04) | G6 extensión / G6 impacto |
| 7 | 0,76 | 0,82–0,86 (0,82 y 0,84) | Izquierdo | Hombro izquierdo al frente | Completa, (1,85 × f, +0,20) | G7 extensión / G7 impacto |
| 8 | 0,86 | 0,92–0,96 (0,92 y 0,94) | Derecho | Hombro derecho al frente | Completa, (1,85 × f, +0,04) | G8 extensión / G8 impacto |

Se recomiendan **19 exposiciones temporales del especial**. Una preparación (0,00–0,16), dieciséis exposiciones de extensión e impacto, una retracción final (0,96–1,04) y una pose de recuperación (1,04–1,20). La división interna en 1,04 es artística. `CombatIdle` queda como referencia de salida. El brazo saliente retrocede durante el comienzo del Windup siguiente y se recoge antes del nuevo impacto. La extensión y la retracción pueden interpolar el brazo y el puño entre poses sin añadir dibujos por cada paso. El cuerpo mantiene sus pies y proporciones. La velocidad se lee por la alternancia, el giro corto de hombros y una sola estela tenue en el trayecto del brazo activo. El puño en impacto debe ser la silueta más clara, y la estela nunca registra golpes.

## Recursos revisados y dibujos requeridos

| Recursos | Inventario y propiedades comprobadas | Uso propuesto |
| --- | --- | --- |
| CombatIdle, CombatWalk, PunchA, PunchB | 4, 8, 4 y 4 PNG. Todos 320 × 384, 192 PPU, pivote (160,30) y filtro Bilinear. | CombatIdle para la salida y referencia de guardia. CombatWalk para pies y proporciones. PunchA/B para contrapesos, hombros y nudillos. |
| GuardStand y HatPutOn | 4 y 5 PNG. 320 × 384, 192 PPU, pivote (160,30), Bilinear. | Referencias de guardia y del sombrero. |
| Pistol cuerpo | 9 PNG de 320 × 384, 192 PPU, pivote (160,30), Point. | 01 y 09 como candidatos para preparación y recuperación. El cuerpo extendido sirve para estudiar la unión de manga y brazo. |
| Pistol extremidades | 6 brazos de 672 × 64 con pivote (12,32), 6 puños de 64 × 64 con pivote (32,32), todos a 192 PPU y Point. | Brazos como referencia de textura, solape y escala horizontal. Puños 05 y 06 como candidatos para pruebas provisionales de silueta. Verificar nudillos y unión antes de reutilizar un puño en el arte final. |

Dibujar dos poses corporales de ráfaga, una por hombro adelantado, con ambos anclajes y sombrero a la espalda. Mantener los 320 × 384 px, 192 PPU y pivote (160,30). Preparar una silueta elástica por brazo con sus uniones de hombro y muñeca y una pose corta de retracción cuando el cambio de silueta lo pida. Dibujar un puño por mano para conservar su lectura anatómica, salvo que las pruebas de encaje permitan incorporar uno de Pistol. Calibrar los lienzos a partir de 1,85 unidades (355,2 px desde la raíz) más el espacio requerido por el puño. La segunda capa de brazo y puño es necesaria para mostrar el relevo durante Windup. Las 19 exposiciones reutilizan poses y no implican 19 PNG corporales.

## Capas, sincronización y cancelación

Pistol crea `Pistol Body`, `Pistol Arm` y `Pistol Fist` como hijos directos de Luffy. `LuffyAnimation` oculta el cuerpo normal y las presentaciones auxiliares mientras el especial está activo, y restaura el cuerpo al terminar. El brazo se coloca a partir del hombro artístico y el eje del puño lógico y se escala solo en X. El puño conserva su escala. Los renderers heredan material y capa del cuerpo original y aplican `flipX` junto con los offsets X reflejados. Las referencias a los sprites se serializan en el componente. [Diseño y validación de Pistol](LUFFY-SPECIAL-001C.md) · [Revisión de capas](LUFFY-SPECIAL-001D.md)

Para Gatling conviene un controlador con recursos propios y dos pares brazo–puño. Puede compartir la coordinación con `LuffyAnimation` y, cuando haya dos consumidores, el código de colocación y limpieza de renderers. Una ampliación directa de `LuffyPistolPresentation` mezclaría datos de una secuencia con el reloj y las ramas del otro especial. Una interfaz común de presentación puede limitarse a si está activo, presentar y limpiar si evita duplicar la gestión del cuerpo normal. Mantener los lectores de fase específicos y el Animator actual para locomoción.

Colocar el par posterior detrás del cuerpo y el anterior delante, con cada puño encima de su brazo dentro de su par. Determinar el par frontal por la pose dibujada y comprobarlo al alternar. El torso oculta el tramo inicial del brazo posterior cuando corresponde. Usar la capa del renderer normal y revisar la oclusión con Coby y Alvida en cámara antes de modificar órdenes globales. Aplicar `flipX` a cada sprite y multiplicar la posición local X de cada anclaje por el sentido una vez. Los offsets Y y la identidad izquierda/derecha se conservan. Evitar invertir además la escala del padre.

La presentación entra en `Preparation` tras la aceptación y consume `PhaseChanged`, `PhaseProgress`, `Punch`, `Arm`, `Facing` e `ImpactArea`. Usa el último tick de combate para alcanzar el borde frontal al entrar en Impact y mantiene la pose máxima hasta abandonar la fase. El inicio de una fase precede al muestreo de ese tick. El rectángulo se usa para ubicar el extremo visual y el código de combate sigue aplicando el daño. Renderizar con los datos de la fase vigente evita desajustes por un cronómetro adicional o por un fotograma que incluya varios pasos de física.

`StopBurst` limpia al terminar Recovery, al perder propiedad, motor activo, suelo o permiso, o al recibir derrota, respawn o desactivación. El cambio de escena desactiva o destruye el objeto. En `Idle` y al desactivar o destruir la presentación, ocultar ambas extremidades y estelas, limpiar los renderers temporales y devolver el cuerpo normal. Completar desde reposo en `CombatIdle` con sombrero a la espalda y, en cancelación, respetar el estado de locomoción válido. El reinicio de encuentro debe verificarse según cómo reinicia al jugador o invalida el permiso existente, sin introducir reglas nuevas.

## Prototipo y próximos pasos

La lámina y el GIF muestran el estudio esquemático en ambos sentidos, con ocho ciclos, retracción y salida. Cian marca el brazo izquierdo, coral el derecho y gris el relevo o la estela. La lámina y el GIF contienen una muestra por exposición más la salida. Son diagramas de poses fuera de Unity. [Lámina](../Logs/LUFFY-SPECIAL-002A/Gatling-lamina.png) · [GIF](../Logs/LUFFY-SPECIAL-002A/Gatling-esquematico.gif)

1. Preparar las dos poses y los pares de extremidades. Comprobar apoyos, hombros, muñecas, escala, sombreado y visibilidad en ambos sentidos.
2. Conectar el controlador a las fases existentes en las dos escenas y ocultar únicamente la superposición esquemática que duplique la presentación.
3. Capturar PlayMode a resolución de juego y revisar el relevo entre brazos, los ocho impactos y la salida. Verificar rechazo, cancelación, desactivación, reinicio y cambio de escena. Ejecutar regresiones de Pistol, Gatling, Bazooka y Alvida.

## Pruebas y Git

Esta etapa verificó código, escenas, importadores y recursos, y generó dos prototipos. Los resultados de Unity 6000.6.7f1 **153/153 EditMode y 156/156 PlayMode** son históricos de 001D. La rama `feature/alvida-boss` parte del respaldo `cfdebe0ec084b8fc7c1f069692b94f3efb0c6532`. El único archivo nuevo visible a Git es este informe. La evidencia queda en `Logs/`, ignorado por Git. El stash de Coby `94cc8cd` sigue intacto.
