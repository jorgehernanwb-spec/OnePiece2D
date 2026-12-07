# ALVIDA-005 — Combate de Alvida

La escena independiente `Assets/_Game/Scenes/AlvidaCombatPreview.unity` reúne una instancia del prefab de movimiento de Alvida, a Luffy jugable con su defensa habitual y una cubierta con un hueco. El panel permite elegir cada golpe y activar una rotación automática que espera a que Alvida termine de avanzar y Luffy esté al alcance de un ataque elegible. La rotación empieza desactivada para poder probar cada golpe, incluso fuera de alcance. La escena queda fuera de la lista de escenas del juego.

## Lógica de combate

| Ataque | Zona | Anticipación | Ventana activa | Recuperación | Daño |
| --- | --- | ---: | ---: | ---: | ---: |
| Sweep | Barrido frontal horizontal a media altura | 0,36 s | 0,16 s | 0,32 s | 16 |
| Smash | Columna estrecha delante de Alvida | 0,70 s | 0,12 s | 0,58 s | 30 |
| Impact | Rectángulo bajo junto al punto de impacto en la cubierta | 0,55 s | 0,18 s | 0,70 s | 24 |

Cada perfil expone tiempos, centro y tamaño de la zona, daño y categoría de guardia en el Inspector. Los centros se miden desde las suelas de Alvida y se reflejan al mirar a la izquierda. En la vista de combate, el rectángulo se dibuja en amarillo durante la anticipación, rojo durante el daño y azul en recuperación. El panel muestra la fase, la salud de Luffy y su resistencia de guardia.

Al lanzar el ataque, Alvida fija su orientación y pausa la aproximación. Cada paso de física de la ventana activa comprueba el solapamiento con los colliders sólidos del Luffy asignado. El primer impacto válido consume el golpe aunque Luffy lo bloquee. El siguiente ataque puede volver a impactar. La recuperación libera el motor al terminar. Fuera de los ataques se conservan la velocidad de 1,55 unidades/s, la parada a 1,80 unidades, Flip X y la protección ante huecos, paredes y límites de arena.

Sweep usa la categoría de puño de `LuffyDefense` y Smash e Impact usan la categoría de espada. Con la guardia frontal en buen estado, el daño y coste respectivos son 2,4 y 20 para Sweep, 10,5 y 25 para Smash, y 8,4 y 25 para Impact. Posición de origen, resistencia, guardia rota e invulnerabilidad siguen las reglas de defensa de Luffy.

La arquitectura existente usa `AttackHitbox` para el combate de Luffy. El espadachín tiene su secuencia de estocada, el corpulento alterna dos golpes y el pistolero combina proyectiles con GunBash. `AlvidaCombat` controla sus propias ventanas y entrega el golpe directamente a la defensa de Luffy por el mismo método de resolución de cuerpo a cuerpo que usan esos ataques.

## Arte e integración pendientes

La lógica y los indicadores de prueba están implementados. Sweep, Smash e Impact esperan su arte y sus clips reales. El Animator de ALVIDA-004 conserva Idle y su estado Walk reservado hasta recibir `Walk_01.png` a `Walk_08.png`. El clip Idle heredado contiene un evento vacío. AlvidaMotor desactiva por defecto el despacho de eventos de animación para que la vista de prueba pueda reproducir ese clip tal como se entregó. El siguiente paso recomendado es importar el Walk original y conectar los clips reales de los tres ataques al preparar su sincronización con las ventanas jugables.

El alcance de esta entrega es el prototipo ofensivo en la escena aislada. La recepción de daño de Alvida, sus dos fases, Gomu Gomu no Bazooka y la incorporación al nivel principal quedan para entregas posteriores.

## Pruebas

Las pruebas de EditMode cubren los perfiles y la composición de la escena independiente. Las de PlayMode cubren las ventanas, el daño único, guardia frontal y trasera, salida y entrada en alcance, orientación, altura de Impact, cancelación y rotación automática.

Unity 6000.6.7f1 ejecutó las suites completas en una copia temporal en modo por lotes. Pasaron **124/124 EditMode** y **125/125 PlayMode**, con cero fallos, omisiones o resultados inconclusos. Se añadieron cuatro casos de EditMode y doce de PlayMode al conjunto de ALVIDA-004. Los XML y los registros de ejecución final están en `Logs/ALVIDA-005/`. La ejecución por lotes cubrió la lógica y la carga de la escena. La presentación gráfica de los indicadores queda sin inspección interactiva.
