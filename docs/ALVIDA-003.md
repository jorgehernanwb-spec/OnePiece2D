# ALVIDA-003 — Movimiento base de Alvida

`AlvidaMotor` controla la aproximación horizontal a un Transform asignado. Reutiliza el patrón de los piratas de resolver el movimiento en `FixedUpdate` con Rigidbody2D y consultas de terreno, con un motor propio para evitar dependencias de combate. El cuerpo es dinámico, interpolado y con rotación bloqueada. Una caja física apoya en el suelo y un material con fricción y rebote cero deja el frenado horizontal a cargo del motor. El origen del prefab sigue en las suelas.

Antes de avanzar, el motor comprueba el apoyo bajo ambos lados de la caja, hace un barrido lateral de altura completa y recorta el paso a los límites horizontales de la arena. Reduce la velocidad al acercarse a la distancia de parada. Usa un margen distinto para retomar la marcha y una zona muerta para orientar el sprite con Flip X.

| Parámetro | Valor inicial |
|---|---|
| Velocidad máxima | 1,55 unidades/s |
| Aceleración y frenado de aproximación | 6 unidades/s² |
| Distancia horizontal de parada | 1,80 unidades entre orígenes |
| Margen para reanudar | 0,25 unidades |
| Zona muerta para orientar | 0,12 unidades |
| Límites X del prefab | −4 a 4, aplicados a la caja completa |
| Límites X de la escena aislada | −4 a 5,5 |
| Máscara de terreno | Default, colliders sólidos |

`AlvidaMovementPreview.controller` conserva un único estado Idle y recibe el booleano `Walking` desde el motor. Idle se reproduce en reposo y durante la marcha con el mismo clip, los seis PNG, pivotes y escala de ALVIDA-002. Quedan pendientes los ocho sprites Walk reales y la transición al nuevo clip.

## Escena y alcance

`Assets/_Game/Scenes/AlvidaMovementPreview.unity` contiene una referencia visual estática de Luffy, dos cubiertas con un hueco entre x = 3 y x = 4 y una instancia del prefab `Assets/_Game/Prefabs/AlvidaMovementPreview.prefab`. Las pruebas cargan esta escena directamente sin incorporarla a la lista de escenas del juego.

La validación cubre superficies estáticas y horizontales. El motor no planifica saltos, rutas alrededor de obstáculos ni movimiento sobre plataformas móviles. La distancia de 1,80 es provisional y sirve para comprobar que se detiene con margen. Los límites recortan la marcha y presuponen que Alvida se coloca inicialmente dentro de la arena. La escena no incorpora interacciones físicas con Luffy, ataques ni fases.

## Validación automatizada

Unity 6000.6.7f1 completó **119/119 EditMode** y **113/113 PlayMode** en la copia temporal, con cero fallos, omisiones o resultados inconclusos. La prueba nueva de EditMode verifica el prefab, el pivote, la escala, la física y la referencia al Idle original. Los cuatro casos nuevos de PlayMode verifican la aproximación y la parada estable, la orientación, el apoyo y la detención en el borde, la pared y el límite de arena. Pasaron también las suites existentes de Luffy, Coby y los tres piratas. Los XML se guardaron en `Logs/ALVIDA-003/`.
