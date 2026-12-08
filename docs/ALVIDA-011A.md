# ALVIDA-011A — Caminata de Alvida

Se integraron los ocho PNG del paquete `ALVIDA-011A_8_Sprites_Walk_Unity.zip` en el estado Walk del Animator de Alvida. Los PNG se conservaron byte a byte y los ocho tienen hashes distintos.

## Archivos

| Ruta bajo el proyecto | Cambio |
| --- | --- |
| `Assets/_Game/Art/Characters/Alvida/ALVIDA-011/Walk/Walk_01.png` a `Walk_08.png` | Ocho PNG RGBA de 512 × 512 px y sus ocho metadatos. Importación Sprite Single, Full Rect, Point, alfa de origen, sin compresión ni mipmaps, 206 PPU y pivote a (256, 37) px desde la esquina inferior izquierda. |
| `Assets/_Game/Art/Characters/Alvida/ALVIDA-011/Alvida_Walk.anim` | Clip y metadato. Una curva de sprites en orden 01–08 a 8 FPS, con Loop Time y un ciclo de un segundo. |
| `Assets/_Game/Art/Characters/Alvida/ALVIDA-011.meta` y `ALVIDA-011/Walk.meta` | Metadatos de las dos carpetas. |
| `Assets/_Game/Art/Characters/Alvida/AlvidaMovementPreview.controller` | Clip asignado al estado Walk. Idle → Walk con `Walking = true` y Walk → Idle con `Walking = false`. Las transiciones son inmediatas. |
| `Assets/_Game/Tests/EditMode/AlvidaMovementAssetTests.cs` | Comprueba las transiciones, la importación de los ocho sprites y el orden, la duración y el bucle del clip. |
| `Assets/_Game/Tests/PlayMode/AlvidaMovementTests.cs` | Comprueba que la aproximación activa Walk con un sprite del ciclo y que la parada devuelve el Animator a Idle. |

## Revisión visual

Se compararon los ocho sprites sobre transparencia y el empalme 08 → 01 contra Idle a la misma escala. Con un umbral de alfa de 224, la silueta mide 459–460 px de alto en Walk frente a 455–468 px en Idle. Los pasos más abiertos ensanchan la silueta hasta 383 px, frente a 356 px en Idle. Ningún píxel de ese umbral toca el borde del lienzo.

Los ocho Walk comparten la misma fila inferior de suela y el empalme 08 → 01 mantiene la altura y el apoyo. La fila tiene índice 36 desde abajo, frente a 37 en Idle. Se conservaron los PNG originales y el pivote solicitado. La diferencia de un píxel queda registrada para el pulido visual si se aprecia al entrar o salir de Walk.

- [Lámina de los ocho cuadros](../Logs/ALVIDA-011A/ALVIDA-011A_Vista_previa.png)
- [Comparación Idle, Walk_08 y Walk_01 con la línea de apoyo](../Logs/ALVIDA-011A/Idle-y-empalme-Walk.png)
- [GIF del ciclo](../Logs/ALVIDA-011A/ALVIDA-011A_Ciclo_Walk.gif)

La revisión gráfica se hizo sobre los PNG y sus previsualizaciones. La activación del Animator se comprobó con las pruebas de Unity. Los archivos de evidencia quedan en `Logs/ALVIDA-011A/`.

## Pruebas y estado de Git

El 8 de diciembre de 2026 se ejecutaron ambas suites completas con Unity 6000.6.7f1, en modo por lotes, sobre una copia aislada. Las dos terminaron con código 0, sin omisiones ni casos inconclusos. Unity volvió a serializar la lista de ajustes de ejecución de URP en la copia temporal. El archivo del proyecto de trabajo quedó intacto.

| Suite | Aprobadas | Fallidas | Informe |
| --- | ---: | ---: | --- |
| EditMode | 144/144 | 0 | [XML](../Logs/ALVIDA-011A/EditMode.xml) |
| PlayMode | 149/149 | 0 | [XML](../Logs/ALVIDA-011A/PlayMode.xml) |

La integración queda local en `feature/alvida-boss` sobre `acf6964`. Se conservaron los recursos de ALVIDA-002 a ALVIDA-010 y el stash de Coby en `94cc8cd`. La lógica de movimiento y combate, los poderes especiales de Luffy y los sprites de Coby quedaron intactos. No se hizo commit, push, merge ni rebase.
