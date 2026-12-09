# ALVIDA-011G — Derrota visual de Alvida

Se importaron los ocho PNG originales de `ALVIDA-011G_8_Sprites_Defeat_Unity.zip`. Los archivos coinciden byte a byte con el paquete.

## Archivos

| Ruta bajo `Assets/_Game/` | Cambio |
| --- | --- |
| `Art/Characters/Alvida/ALVIDA-011/Defeat/` | `Defeat_01.png` a `Defeat_08.png`, sus ocho metadatos y el de la carpeta. RGBA de 768 × 512 px, Sprite Single, Full Rect, Point, sin compresión ni mipmaps, 206 PPU y pivote (384, 37) px desde abajo a la izquierda. |
| `Art/Characters/Alvida/ALVIDA-011/Alvida_Defeat.anim` | Clip y metadato. Ocho sprites en 1,68 s, sin bucle ni eventos, con una sola curva `SpriteRenderer.m_Sprite`. |
| `Art/Characters/Alvida/AlvidaMovementPreview.controller` | Estado Defeat, con la primera transición desde Any State. Mantiene el último cuadro hasta el reinicio explícito del encuentro. |
| `Scripts/Enemies/AlvidaAttackPresentation.cs` | Escucha `AlvidaBoss.Defeated` y muestra Defeat con prioridad sobre las poses de ataque y Hit. |
| `Tests/EditMode/AlvidaCombatAssetTests.cs` y `Tests/PlayMode/LuffyBazookaTests.cs` | Verifican importación, prioridad y pose final sostenida en el remate real con Bazooka, además de la regresión del disparo fallido. |

## Funcionamiento

La única señal que solicita Defeat es el evento existente `AlvidaBoss.Defeated`. El combate lo emite al recibir daño válido de Bazooka cuando Alvida ya está Vulnerable. El golpe que la deja a 1 HP, el lanzamiento y el gasto de energía por sí solos conservan la presentación anterior. El combate sigue controlando la detención del motor y de los ataques. Se conservaron los 750 HP, el daño, las hitboxes y los poderes de Luffy.

| Tramo | Inicio de los fotogramas |
| --- | --- |
| Reacción | 01 a 0,00 s · 02 a 0,18 s |
| Caída | 03 a 0,36 s · 04 a 0,60 s |
| Contacto con la cubierta | 05 a 0,84 s · 06 a 1,08 s |
| Pose final | 07 a 1,32 s · 08 a 1,50 s |

El Animator conserva `Defeat_08` al completar los 1,68 s. La salida está reservada al reinicio explícito del encuentro. El clip usa el Flip X existente y el desplazamiento de la caída está dibujado en los sprites, sin animar la posición del objeto ni sus colliders. Stagger sigue disponible como clip independiente.

## Revisión visual

- A 206 PPU, la silueta visible de `Defeat_01` mide 420 px de alto frente a 458 px en `Idle_01`. La maza se separa en 04 y queda en la cubierta en 06–08. En 05 queda fuera de la pose y aparece de nuevo al aterrizar. La imagen abierta y la reflejada conservan margen para la maza y el sombrero.
- La maza de 07 y 08 llega a la línea de cubierta, pero la parte más baja del cuerpo a la derecha de la maza queda por encima. En 08, al medir desde la columna 320 del PNG y con alfa ≥ 224, el punto más bajo está 19 px por encima del pivote. La pose puede verse suspendida aunque el objeto y la colisión sigan apoyados.
- Quedan pendientes el filo claro alrededor del contorno en fondo oscuro, la bota aparentemente duplicada de 05, la continuidad del arma en 04–06 y el empalme 07–08. El calzado rojo conserva la paleta del paquete. Ningún píxel con alfa toca el perímetro del lienzo. Se conservaron los PNG para revisar esas correcciones en el arte y aprobarlas en Game View.

- [Ocho poses sobre fondos claro y oscuro](../Logs/ALVIDA-011G/Defeat-dos-fondos.png)
- [Comparación con Idle, maza y Flip X](../Logs/ALVIDA-011G/Defeat-comparacion-y-flip.png)
- [GIF del paquete](../Logs/ALVIDA-011G/ALVIDA-011G_Secuencia.gif)

## Pruebas y estado de Git

El 8 de diciembre de 2026 se ejecutaron las suites completas con Unity 6000.6.7f1 en una copia aislada. Ambas devolvieron código 0, sin omisiones ni casos inconclusos.

| Suite | Aprobadas | Fallidas | Informe |
| --- | ---: | ---: | --- |
| EditMode | 150/150 | 0 | [XML](../Logs/ALVIDA-011G/EditMode.xml) |
| PlayMode | 154/154 | 0 | [XML](../Logs/ALVIDA-011G/PlayMode.xml) |

PlayMode ejecutó el remate real con Bazooka. El primer golpe dejó a Alvida Vulnerable sin solicitar Defeat y el siguiente impacto válido emitió el evento una vez. El cuadro 08 se mantuvo más allá de la duración del clip, con la orientación conservada, la posición estable y los ataques bloqueados. Pasaron también el disparo fallido y el reinicio explícito del encuentro.

La integración queda local en `feature/alvida-boss` sobre `f36c129`. Se preservaron el trabajo de Hit y Stagger, el stash de Coby (`94cc8cd`) y los archivos de juego de Luffy, Coby y los demás enemigos. No se hizo commit, push, merge ni rebase.
