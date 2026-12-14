# ALVIDA-002 — Idle de Alvida en Unity

La escena independiente `Assets/_Game/Scenes/AlvidaIdlePreview.unity` muestra a Alvida frente a una referencia estática del primer Idle de Luffy. Ambos están a escala unitaria y comparten una línea de apoyo. El prefab de Alvida contiene Transform, SpriteRenderer y Animator. Su controlador tiene un único estado Idle.

## Recursos

- Seis PNG originales `Idle_01` a `Idle_06` y sus metadatos en `Assets/_Game/Art/Characters/Alvida/ALVIDA-002/Idle/`. Cada imagen es RGBA de 512 × 512 px.
- Importación Sprite Single, Full Rect, Point, sin compresión ni mipmaps, con alfa del PNG y 206 PPU. El pivote común está en (256, 37) px desde el borde inferior izquierdo del lienzo. La última fila con alfa ≥ 224 coincide en los seis cuadros.
- `Alvida_Idle.anim` y `AlvidaIdlePreview.controller` junto a la carpeta Idle. El clip muestra seis cuadros a 6 FPS, dura un segundo y vuelve a Idle_01 al cerrar el bucle.
- `Assets/_Game/Prefabs/AlvidaIdlePreview.prefab` y su escena de prueba. La escena deja a Alvida mirando hacia Luffy mediante Flip X. El prefab conserva la orientación original.

## Escala y arte

Luffy mide 296 px visibles a 192 PPU, unas 1,54 unidades de Unity. Alvida mide 455–468 px a 206 PPU, unas 2,21–2,27 unidades y 1,43–1,47 veces la altura de Luffy. La silueta completa mide 2,41–2,48 veces el ancho visible de Luffy, incluidos el abrigo y la maza. La composición estática comparativa está en `Logs/ALVIDA-002/scale-comparison.png`.

La maza permanece en la misma mano del dibujo original. Los cuadros 03 y 04 levantan más la maza y la parte alta de la silueta. Entre los extremos hay 13 px de diferencia de altura y 9 px de ancho. Revisa si el movimiento de la mano, el contorno del sombrero, los detalles del rostro y la posición de la maza se leen como respiración al reproducir la secuencia. Se conservaron los PNG originales.

## Validación en Unity

1. Abre `Assets/_Game/Scenes/AlvidaIdlePreview.unity` desde Project y pulsa Play. En Game View, usa una relación de aspecto 16:9.
2. Observa varios bucles y usa pausa y Step para comprobar el orden de los cuadros y el regreso de 06 a 01. Comprueba el contacto de las botas, los bordes transparentes, el sombrero completo y la maza.
3. Selecciona Alvida en la jerarquía y alterna Sprite Renderer → Flip X durante Play. Comprueba el apoyo, el encuadre y el espacio entre la maza y Luffy en las dos orientaciones.

## Git

`feature/alvida-boss` parte del commit `ca89590` de `origin/main`, que ya incluye el PR #3 de Coby. La documentación local de Coby quedó guardada en el stash «Coby GIT-006 documentación local antes de ALVIDA-002».

## Resultados de pruebas

Unity 6000.6.7f1 verificó los seis sprites importados, los pivotes, el muestreo del clip cuadro por cuadro, el bucle de un segundo y las referencias de la escena y del prefab. En la copia temporal pasaron 118/118 EditMode y 109/109 PlayMode, con cero fallos, omisiones o resultados inconclusos. Los XML están en `Logs/ALVIDA-002/`. Queda pendiente aprobar visualmente el movimiento en Game View.
