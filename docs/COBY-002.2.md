# COBY-002.2 — Colores y persecución corregidos

## Color de Coby

La reproducción de Play Mode encontró SpriteRenderer.color en (0,47; 0,75; 0,90; 1), el color celeste del marcador de COBY-001. El multiplicador del renderer seguía activo con los sprites definitivos. ObserverPresentation cambia la referencia del sprite y flipX durante Idle, Walk, Look y ScaredCover. El prefab usa Sprite-Lit-Default y PrototypeMovement tiene una luz global blanca de intensidad 1. Se restauró el multiplicador blanco opaco en CobyObserver.prefab. El material y los 24 PNG, la escala y los pivotes se conservan. Las pruebas de Play Mode comprueban que no hay MaterialPropertyBlock y que el renderer conserva el blanco en las cuatro secuencias.

## Persecución

El centro del encuentro está en x = 11,55. El radio de adquisición se conserva en 9 unidades para la zona grupal y 5 para la detección personal. Tras COBY-002.1, el margen de 3 dejaba el límite occidental de persecución cerca de x = −0,45. Coby comienza en x = −4,15. El recorrido anterior terminaba en x = 2,2 y por eso validaba el cruce del límite de adquisición de x = 2,55, pero quedaba corto para comprobar la retirada detrás de Coby. Al salir de la zona de persecución, el espadachín liberaba su turno y frenaba aunque tuviera visión. Pasado 1 s, cambiaba a Idle. En la comparación previa, el espadachín frenó al cruzar el límite antiguo y acabó en Idle en x = 4,57 en ambas pasadas, con Coby activo e inactivo. La comprobación en el límite confirmó visión libre y distancia personal inferior a 7 unidades.

Las barras son Training Target y Training Pirate Shooter, con BoxCollider2D de tipo trigger. Sirven para practicar golpes, defensa y disparos. Los rayos de terreno de SwordsmanMotor excluyen los triggers. Coby y su capa visual carecen de colliders. La reproducción comprueba ambos colliders de entrenamiento y la visión libre durante el retroceso.

PrototypeMovement añade 7 unidades al tramo occidental de la zona para espadachines con un objetivo adquirido. El nuevo límite está cerca de x = −7,45, antes de la posición inicial del pistolero en x = −7,8. La extensión no cambia el radio de adquisición ni el alcance personal de persecución de 7 unidades. Se conservan la comprobación de obstáculos y huecos, la tolerancia de visión de 0,8 s y el abandono tras 1 s fuera de los límites. El coordinador mantiene su turno y su intervalo.

## Archivos

- Prefabs/CobyObserver.prefab y Scenes/PrototypeMovement.unity.
- Scripts/Enemies/PirateSwordsman.cs y SwordsmanEncounter.cs.
- Tests/EditMode/CobyAssetTests.cs y Tests/PlayMode/LuffyMovementTests.cs.

## Validación manual en Game View

1. Abre PrototypeMovement y compara el PNG de Idle con Coby sobre el fondo azul. Mira el cabello, la camisa, la piel y las botas. Camina para ver Walk, ataca desde una distancia segura para ver Look y acerca una amenaza para ver ScaredCover. En el Inspector, el SpriteRenderer debe conservar blanco y alfa 1.
2. Acércate a los espadachines y retrocede hacia la cubierta oeste. Pasa x = 2,55 y x = −0,45, cruza la posición inicial de Coby y detente aproximadamente en x = −5,8. El espadachín debe seguir por cubierta al disponer de visión y alcance.
3. Repite el recorrido con el GameObject CobyObserver desactivado durante Play. Las barras de entrenamiento deben seguir presentes. Si en Play colocas una pared sólida entre Luffy y el espadachín, la pared debe detenerlo y bloquear la visión. Si Luffy se aleja más allá de x = −7,45 sin salir del barco, el espadachín debe perder el objetivo tras su margen.

## Resultados

Unity 6000.6.7f1 reprodujo el tinte y el final de persecución previo en una copia temporal. La ejecución final pasó **115/115 EditMode y 103/103 PlayMode**, con cero fallos y cero omisiones. Dio el mismo resultado con Coby activo e inactivo durante el retroceso, el cruce del tramo oeste y el abandono fuera de la zona ampliada. Pasaron la obstrucción temporal con pared real, las regresiones de plataformas y combate y la validación del renderer en las cuatro secuencias. La prueba fue en modo batch y la comparación de colores en Game View queda pendiente.
