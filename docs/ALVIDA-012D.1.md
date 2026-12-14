# ALVIDA-012D.1 — Reconstrucción piloto de Hit_01

El piloto partió de `7297f26ec4a8e05f9fa0cf3b1ac398d2e2dadcbf` en `feature/alvida-boss`, con el árbol limpio y el stash de Coby `94cc8cd` intacto. Se revisaron ALVIDA-011E, ALVIDA-012B y ALVIDA-012C.2.

## Referencias y diagnóstico

| Referencia | Qué muestra |
| --- | --- |
| `Idle_01` | Botas violetas con puntera y suela completas. La maza tiene un mango largo y una cabeza alargada con púas grandes. Los dedos se leen delante del mango. |
| `Sweep_01` | La cabeza alargada aparece en otro ángulo, con el mango sujeto con las dos manos y las púas repartidas por el perfil. |
| `Smash_08` | Cabeza redonda y mango más corto, más cercanos al dibujo de Hit. Se ve el perímetro inferior completo y las púas tienen volumen. |
| Lámina fuente de `Hit_01` | Se ven el remate de la cabeza y las punteras de la misma pose. Al registrar la lámina sobre el sprite, la cabeza y las suelas se prolongan por debajo de la línea de apoyo actual. |

`Hit_01` tiene una altura total próxima a Idle. El sombrero y la cabeza ocupan una fracción mayor, las piernas se leen más cortas y el cuerpo se inclina con la reacción. La superposición usa el mismo tamaño de píxel y alinea el centro y la altura del pivote. Incluye la maza y las marcas de reacción, que también explican parte de la diferencia de silueta. Las referencias presentan dos diseños de maza, por lo que sirven para estudiar giro y agarre, pero hace falta definir qué cabeza corresponde al modelo final.

## Prueba y decisión

Se probó elevar la cabeza mediante un giro del mango hacia la izquierda alrededor del puño y cerrar las punteras en violeta. El redibujo completo muestra una cabeza cerrada y dos punteras más voluminosas. También cambia el dibujo de la cara, la iluminación y la silueta de la ropa. Llevado a escala de revisión de 768 × 512, sus suelas llegan a la fila 488 con alfa ≥ 224, 14 px por debajo de la fila de apoyo del original (474).

Se probó también incorporar únicamente la cabeza, el tramo visible del mango y las punteras al lienzo original de 768 × 512. Mantener el puño original hizo visible una discontinuidad en el agarre y el encaje del calzado dejó un empalme duro en los tobillos. Además, la cabeza se lee más pequeña, con púas distintas a las del original. Ambos candidatos quedan como material de comparación fuera de `Assets`. El PNG original sigue en uso y conserva resolución, 206 PPU y pivote (384,37).

Para el siguiente redibujo hace falta una referencia aprobada de la maza desde el ángulo de Hit, con el perímetro completo, el patrón de púas y un dibujo de la mano por delante del mango. El boceto de la misma pose debe resolver el ángulo del mango y el volumen de ambas punteras por encima de la fila 474. Esto permite conservar el anclaje y comprobar el giro y el agarre antes de añadir color. El prototipo no se trasladó a los otros cuadros.

## Comparaciones

- [Idle, Sweep y Smash frente a Hit](../Logs/ALVIDA-012D.1/referencias.png)
- [Antes, propuesta, Idle y Flip X](../Logs/ALVIDA-012D.1/comparacion.png)
- [Detalle de la cabeza y el agarre](../Logs/ALVIDA-012D.1/detalle-maza.png)
- [Detalle de las punteras y la línea de apoyo](../Logs/ALVIDA-012D.1/detalle-botas.png)
- [Superposición de siluetas al mismo tamaño](../Logs/ALVIDA-012D.1/siluetas.png)
- [Evaluación de los dos candidatos](../Logs/ALVIDA-012D.1/evaluacion-parche.png)

## Pruebas y estado

Se comprobó que `Assets/` coincide con el respaldo. Dado que el piloto no sustituyó el PNG, se mantienen como resultados previos los de GIT-014, 150/150 EditMode y 154/154 PlayMode. El único cambio del árbol de trabajo es este informe. Las imágenes se guardaron en `Logs/`.
