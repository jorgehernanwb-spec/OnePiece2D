# COBY-003 — Movilidad entre plataformas

Coby conserva el seguimiento de COBY-002.1 y las pausas de Observe y Scared. Cuando Luffy está apoyado a otra altura, o un avance horizontal se detiene, Coby busca un destino con apoyo. La búsqueda usa la posición real de los pies de Luffy y respeta la separación mínima. La cubierta de PrototypeMovement ya ofrece un hueco de 1,2 unidades entre x = 8 y x = 9,2, por lo que la escena conserva su geometría y sus encuentros.

## Movimiento y seguridad

ObserverMotor decide si una trayectoria es viable y la ejecuta con MovePosition en pasos de física. Busca superficies en la máscara de terreno Default. Comprueba ambos lados de la suela en el destino y barre un volumen de 0,36 × 0,90 a lo largo del arco. Rechaza paredes y destinos sin apoyo. El motor conserva su Rigidbody2D cinemático y sus consultas de terreno. Coby sigue careciendo de collider registrado, DamageReceiver y turno de ataque.

| Parámetro | Valor inicial |
| --- | --- |
| Impulso vertical y gravedad del arco | 5,5 unidades/s y 18 unidades/s² |
| Velocidad horizontal máxima en el aire | 6 unidades/s |
| Tramo de búsqueda horizontal | 3,6 unidades |
| Subida y bajada admitidas | 0,72 y 1,10 unidades |
| Tolerancia de altura del destino | 0,18 unidades |
| Intervalo mínimo entre búsquedas | 0,25 s |
| Aterrizaje | 0,32 s |

Al despegar, el destino queda fijado hasta completar el arco. Si Luffy gira o reaparece mientras Coby vuela, la nueva posición se evalúa tras aterrizar. Observe y Scared mantienen prioridad en el suelo. Si no hay una trayectoria admisible, Coby espera o se aproxima caminando mientras exista apoyo. El planificador es local, para superficies estáticas y dentro de los límites anteriores. No resuelve plataformas móviles, cambios de terreno durante el vuelo, saltos verticales a través de plataformas sólidas ni cadenas que requieran alejarse primero de Luffy.

## Presentación

Jump, Fall y Land enlazan cuatro sprites cada una. Jump avanza durante el ascenso, Fall durante el descenso y Land reproduce una sola vez los cuatro fotogramas tras llegar a la superficie. Las claves visuales usan el progreso del movimiento. El objeto físico y la capa visual conservan sus escalas.

Los doce PNG de 512 × 384 usan Sprite Single, Point, alfa y 160 PPU. La referencia opaca de las suelas está en la fila 325, con pivote centrado horizontalmente y y = 58/384. Los PNG aéreos oscilan entre 169 y 214 px de alto por la flexión de piernas y el cambio de pose. La altura aprobada en Idle se conserva. La inspección de alfa no registró bordes claros opacos bajo el umbral de la auditoría. Los PNG y metadatos de las cuatro secuencias previas se conservan. Queda pendiente revisar la continuidad de poses con la cámara del juego.

## Archivos

Se añadieron los metadatos de importación de Jump, Fall y Land y se enlazaron en CobyObserver.prefab. Se ampliaron ObserverMotor, CobyObserver, NearbyCombat y ObserverPresentation. Se ampliaron CobyAssetTests y LuffyMovementTests.

## Validación manual en Game View

1. Entra en Play en PrototypeMovement. Camina por la primera cubierta y verifica el seguimiento habitual. Cruza con Luffy el hueco de x = 8 a x = 9,2 y aterriza cerca de x = 12,4. Deja despejado el recorrido para que Coby se acerque al borde, salte y aterrice. Pausa y usa Step para observar Jump, Fall y Land.
2. Para aislar subida y bajada, usa dos plataformas de prueba en Default con una diferencia de 0,5 unidades, una separación inferior a una unidad y espacio para que Luffy quede al menos 3 unidades por delante de Coby. Repite en ambos sentidos. Añade una pared temporal entre ellas o aumenta el hueco para comprobar que Coby espera.
3. Cambia la dirección de Luffy en pleno salto o acerca un pirata a la zona de aterrizaje. Comprueba que Coby termina el arco, aterriza una vez y luego vuelve a evaluar el seguimiento o el peligro. Repite tras perder una vida y tras reiniciar con R.

## Resultados

Unity 6000.6.7f1 ejecutó ambas suites en una copia temporal. La ejecución final pasó **118/118 EditMode y 107/107 PlayMode**, sin fallos ni omisiones. Los casos nuevos verificaron los 12 recursos, el cruce del hueco de la escena con Jump, Fall y Land, la parada a distancia, las plataformas de distinta altura y el rechazo de paredes o destinos sin apoyo. Pasaron las regresiones de neutralidad, seguimiento, miedo, combate, persistencia y reinicio. En una primera pasada se corrigió la sobrescritura de Jump_01 por Idle en el paso de despegue. La revisión interactiva en Game View queda pendiente.
