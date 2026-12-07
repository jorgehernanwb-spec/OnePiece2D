# ALVIDA-004 — Preparación de Walk

La auditoría de `Assets/_Game/Art/Characters/Alvida/` encontró seis PNG Idle y **0 de los 8 PNG Walk**. El Animator queda preparado. El clip Walk y la aprobación de su animación quedan pendientes del arte.

## Entrega gráfica pendiente

Entregar `Walk_01.png` a `Walk_08.png` en `Assets/_Game/Art/Characters/Alvida/ALVIDA-004/Walk/`. Los ocho PNG deben ser distintos, RGBA con fondo transparente y de 512 × 512 px. Mantener la silueta, las proporciones y la orientación hacia la derecha del Idle. Importar como Sprite Single, Full Rect, Point, sin compresión, a 206 PPU y con pivote común en (256, 37) px desde la esquina inferior izquierda. La suela en carga debe coincidir con la línea de apoyo del Idle. El pie que pasa puede levantarse durante su paso.

La secuencia debe mostrar dos pasos alternados. Usar 01–04 para contacto, carga, paso y elevación de una pierna, y 05–08 para las mismas fases con la otra. Mantener el agarre de la maza mientras brazo y abrigo acompañan el peso del paso. Conservar la forma del sombrero, cabello y cuerpo, y comprobar el empalme de 08 a 01. El avance horizontal lo proporciona el motor, así que la pose debe animarse alrededor del mismo origen.

## Conexión del Animator

`AlvidaMovementPreview.controller` conserva Idle como estado inicial y añade Walk como estado reservado, sin Motion asignado. `Idle → Walk` tiene la condición `Walking = true` y está silenciada. `Walk → Idle` tiene la condición `Walking = false`. Ambas transiciones son inmediatas, sin tiempo de salida ni mezcla de sprites. Mientras falte el arte, el motor actualiza `Walking` y el Animator se queda en Idle.

Al recibir los PNG, crear `Alvida_Walk.anim` en `ALVIDA-004/` con una curva de `SpriteRenderer.m_Sprite`, orden 01–08 y Loop Time activo. Ajustar la cadencia al paso de 1,55 unidades/s. Asignar el clip al estado Walk, quitar Mute en la transición de entrada y actualizar las pruebas de EditMode y PlayMode para verificar el clip y la secuencia Idle → Walk → Idle.

## Movimiento

La escena de prueba, el prefab y el motor de ALVIDA-003 conservan la velocidad máxima de 1,55 unidades/s, la parada a 1,80 unidades, Flip X y las comprobaciones de huecos, paredes y arena.

## Pruebas

Unity 6000.6.7f1 completó **120/120 EditMode** y **113/113 PlayMode** en la copia temporal, con cero fallos, omisiones o resultados inconclusos. EditMode comprobó el estado inicial, las condiciones y la entrada silenciada. PlayMode comprobó que el motor activa y desactiva `Walking` y que Idle sigue mostrando sus sprites en ambos casos. Pasaron las regresiones de Alvida, Luffy, Coby y los tres piratas. Los XML están en `Logs/ALVIDA-004/`. La reproducción de Walk queda pendiente de recibir el clip real.
