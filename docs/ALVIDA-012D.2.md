# ALVIDA-012D.2 — Reconstrucción piloto de Hit_01

Se sustituyó únicamente `Assets/_Game/Art/Characters/Alvida/ALVIDA-011/Hit/Hit_01.png` en `feature/alvida-boss`. El piloto conserva el cuerpo, la pose general, la orientación y el encuadre del original. Las modificaciones visibles se limitan al arma, la mano que la sujeta y ambas botas.

- **Maza.** Se completó la cabeza redonda con púas siguiendo `Smash_08`. Se inclinó el mango hacia fuera para dar espacio al perímetro inferior y se retocó la mano para que los dedos cubran el mango. Se usó `Sweep_01` como referencia de agarre. La cabeza se lee completa en ambos sentidos.
- **Botas.** Se dio volumen a las punteras violetas y se cerraron las discontinuidades de la suela. Ambas botas alcanzan la fila 474, contada desde arriba a partir de cero. La comprobación del alfa encontró cero píxeles visibles por debajo de esa fila.
- **Unity.** El PNG sigue siendo de 768 × 512. Se conserva el metadato de importación con 206 PPU y pivote (384, 37). Los otros tres cuadros, el clip y el Animator conservan sus archivos.
- **Pendientes.** La cabeza nueva se lee algo más pequeña que la referencia de Smash. El ángulo del mango cambia al pasar a `Hit_02`, que mantiene su dibujo anterior. Persisten diferencias de estilo y proporción respecto de Idle y algunos bordes claros heredados fuera del redibujo.

## Comparaciones

- [Antes y después con Idle y Flip X](../Logs/ALVIDA-012D.2/piloto/comparacion.png)
- [Detalle de la cabeza, el mango y la mano](../Logs/ALVIDA-012D.2/piloto/detalle-maza.png)
- [Punteras y línea de apoyo](../Logs/ALVIDA-012D.2/piloto/detalle-botas.png)
- [Superposición de siluetas](../Logs/ALVIDA-012D.2/piloto/siluetas.png)

Los intentos descartados permanecen en `Logs/ALVIDA-012D.2/piloto/`.

## Validación en Unity

EditMode completo aprobó 150/150. PlayMode aprobó 1/1 en la prueba específica de reacción a daño ordinario, orientación y retorno a Idle. Evidencia en [EditMode](../Logs/ALVIDA-012D.2/piloto/EditMode.xml) y [PlayMode](../Logs/ALVIDA-012D.2/piloto/PlayMode.xml).
