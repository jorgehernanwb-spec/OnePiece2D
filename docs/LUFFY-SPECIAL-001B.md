# LUFFY-SPECIAL-001B — Sprites base de Gomu Gomu no Pistol

El trabajo parte de `258fa284bdec52466e2470e772f725fd14c883c9` en `feature/alvida-boss`. Se revisaron el ZIP de referencias de Pistol, CombatIdle, CombatWalk, PunchA y PunchB. Se conservó el informe local [LUFFY-SPECIAL-001A](LUFFY-SPECIAL-001A.md) y el stash de Coby `94cc8cd`.

## Recursos

Ubicación de producción `Assets/_Game/Art/Characters/Luffy/Specials/Pistol/`.

| Carpeta | PNG | Resolución | Pivote desde abajo a la izquierda |
| --- | ---: | --- | --- |
| `Cuerpo` | 9 | 320 × 384 | (160, 30) px |
| `Brazo` | 6 | 672 × 64 | (12, 32) px |
| `Puno` | 6 | 64 × 64 | (32, 32) px |

Los 21 PNG tienen metadatos Sprite Single, 192 PPU, filtro Point, sin mipmaps y sin compresión. Se conservaron los pies, el sombrero a la espalda y las proporciones a partir de CombatIdle y PunchA. El cuerpo extendido reutiliza el mismo dibujo de apoyo en las exposiciones consecutivas. Se separó el antebrazo original, se ajustó la unión con el hombro y se compuso el brazo largo con una referencia de textura generada con ImageGen. Los puños se separaron de PunchA y PunchB y conservan sus bordes. El puño de `06` cambia ligeramente de silueta a la misma distancia de impacto.

## Orden y anclajes

| Exposición | Inicio nominal | Lectura | Centro del puño desde el pivote del cuerpo en X |
| --- | ---: | --- | ---: |
| Pistol_01 | 0,00 s | Guardia inicial | Puño incorporado |
| Pistol_02 | 0,10 s | Carga | Puño incorporado |
| Pistol_03 | 0,18 s | Inicio de extensión | +31 px |
| Pistol_04 | 0,23 s | Extensión media | +323 px |
| Pistol_05 | 0,28 s | Impacto inicial a alcance máximo | +614 px |
| Pistol_06 | 0,33 s | Impacto sostenido a alcance máximo | +614 px |
| Pistol_07 | 0,38 s | Inicio de retracción | +614 px al entrar |
| Pistol_08 | 0,45 s | Retracción avanzada | +353 px |
| Pistol_09 | 0,52 s | Recuperación hasta 0,72 s | Puño incorporado |

En las exposiciones `03`–`08`, colocar los renderers en orden cuerpo, brazo, puño. El pivote del brazo está en (+3, +205) px respecto del pivote del cuerpo. El puño va a +205 px en Y y al desplazamiento X de la tabla. Al reflejar, aplicar Flip X a cada renderer e invertir sus desplazamientos X respecto de la raíz. La altura dibujada del puño debe confrontarse con el hombro lógico del juego al integrar. Las exposiciones `01`, `02` y `09` llevan ambos puños en el cuerpo. Las capas adicionales se ocultan en esas poses.

`05` y `06` sostienen la extensión de 3,20 unidades entre 0,28 y 0,38 s. Al entrar en `07` el brazo empieza a retirarse desde esa posición. Las marcas de tiempo son una guía de exposición y la lógica de `LuffyPistol` sigue siendo la fuente de verdad de la fase y del extremo real. El alcance renderizado se redondeó a píxeles en las láminas. La integración debe usar el alcance lógico exacto.

## Validación y pendientes

La lámina y los GIF se compusieron con los PNG entregados y comprueban el apoyo, la continuidad del brazo, el puño completo y el reflejo. Son vistas previas fuera de Unity. Los dos GIF tienen nueve cuadros y una duración total de 0,72 s. El estilo del tramo elástico es deliberadamente más simple que el cuerpo. Queda revisar el contraste y el solape de la manga contra el escenario durante PlayMode. La vista previa aún muestra cambios de pose por exposiciones. La siguiente etapa debe conectar la presentación a las fases de Pistol y comprobar la retracción y la limpieza de capas al cancelar, sin retocar el daño.

Unity 6000.6.7f1 importó y verificó **21/21 sprites** en una copia temporal: tamaño, pivote, PPU, modo Single, filtro Point, compresión y mipmaps. La primera comprobación detectó filtro Bilinear en la plantilla de importación. Se corrigió el metadato y se repitió la importación. [Registro final](../Logs/LUFFY-SPECIAL-001B/Unity-import-verificado.log)

[Lámina de nueve exposiciones y CombatIdle](../Logs/LUFFY-SPECIAL-001B/Pistol-lamina.png) · [GIF a la derecha](../Logs/LUFFY-SPECIAL-001B/Pistol-derecha.gif) · [GIF con Flip X](../Logs/LUFFY-SPECIAL-001B/Pistol-Flip-X.gif)

Se añadieron los sprites y sus metadatos de carpeta y textura. No se editaron sprites base, código, clips ni Animator. El árbol conserva el informe anterior y los cambios nuevos quedan locales.
