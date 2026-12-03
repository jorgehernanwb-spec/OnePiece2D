# COBY-001 — NPC observador

Coby aparece en PrototypeMovement como un marcador temporal. Camina por la cubierta, se detiene durante un combate cercano y luego reanuda su recorrido.

## Arquitectura

- **CobyObserver** controla Idle, Walk y Observe y guarda el punto de destino. Idle espera entre 2 y 4 s. Walk recorre el tramo a 1 unidad/s. Observe orienta a Coby hacia Luffy y mantiene la pausa 0,8 s desde la última señal de combate. Si interrumpió una marcha, retoma el mismo destino. Ante un tramo bloqueado vuelve a Idle.
- **ObserverMotor** mueve un Rigidbody2D cinemático interpolado con MovePosition. Su volumen de consulta mide 0,36 × 0,90. Antes de avanzar comprueba apoyo actual y bajo el borde delantero, y barre el volumen contra obstáculos sólidos en la capa Default. Las plataformas y el suelo deben estar en la máscara configurada. Los puntos de ruta son desplazamientos horizontales editables en el Inspector desde la posición inicial. La escena usa (2,8, −1,15) y dos puntos con offsets 0 y 1,2.
- **NearbyCombat** usa las señales existentes. Dentro de 6 unidades de Luffy, observa un ataque de Luffy cerca de un oponente válido, una hitbox activa de un oponente cercano o un proyectil activo que pasa cerca de ambos. El radio alrededor de Luffy es 2,5 unidades. Caminar cerca y atacar al aire lejos de oponentes carecen de señal de combate. El sensor consulta proyectiles a intervalos de 0,1 s.
- **ObserverPresentation** prepara 6 espacios para Idle, 8 para Walk y 4 para Look, a 8 fotogramas/s. En esta etapa usa el sprite geométrico de PrototypeFloor como marcador celeste, que pasa a dorado en Observe. El giro horizontal se aplica al SpriteRenderer. COBY-002 debe completar las secuencias y calibrar el pivote de los sprites definitivos.

## Neutralidad y ciclo de la escena

El prefab usa la capa Ignore Raycast y carece de Collider2D, DamageReceiver, hitbox, HP y membresía en el encuentro. Así queda fuera de las consultas de daño, los barridos de proyectiles y el contacto físico con actores. El apoyo y el bloqueo con terreno se conservan mediante las consultas del motor. La ruta es horizontal sobre una cubierta fija. Si falta apoyo o la salida está bloqueada, Coby permanece en el tramo seguro. El motor no resuelve desniveles ni sigue plataformas móviles.

Coby es una instancia de escena. Reaparecer con una vida disponible conserva la instancia y su recorrido. El reinicio completo con R recarga la escena y restablece su posición inicial junto con los demás objetos de PrototypeMovement.

## Archivos

- Scripts y metadatos en Assets/_Game/Scripts/Npc.
- Assets/_Game/Prefabs/CobyObserver.prefab y su meta.
- Instancia del prefab en Assets/_Game/Scenes/PrototypeMovement.unity.
- CobyAssetTests.cs y su meta en EditMode. Casos añadidos a LuffyMovementTests.cs en PlayMode.

## Validación manual en Unity

1. Abre PrototypeMovement y entra en Play. A la derecha del objetivo de entrenamiento busca el marcador celeste. Tras 2–4 s debe andar entre los dos puntos de cubierta. Pasa a su lado caminando y comprueba que ni se detiene por tu paso ni te bloquea.
2. Ataca al objetivo de entrenamiento con J o K dentro de su campo de observación. El marcador debe cambiar a dorado y quedarse quieto. Termina el combate y comprueba que vuelve al recorrido.
3. Durante Play, coloca una caja sólida en Default en mitad de la ruta o mueve un punto de prueba a un borde. Confirma que Coby se detiene antes del obstáculo o del vacío. Sal de Play para descartar la prueba.
4. Pierde una vida y comprueba que sigue habiendo un único Coby. Completa Game Over y pulsa R. Debe volver a su punto inicial.

## Resultados

Unity 6000.6.7f1 ejecutó las suites completas en una copia temporal con **111/111 EditMode y 97/97 PlayMode**, sin fallos ni omisiones. Se verificaron el prefab, las secuencias reservadas, la ruta, la espera, el giro, la pausa y reanudación, el apoyo, el bloqueo por terreno y el paso libre de Luffy y de proyectiles. Las regresiones de tres vidas verificaron que Coby conserva una única instancia en los dos respawns y vuelve a su punto inicial al reiniciar con R. La prueba de paso del proyectil emitió un aviso de Unity por usar un sprite Tight en un renderer Sliced de prueba. El aviso no afecta al prefab de Coby.
