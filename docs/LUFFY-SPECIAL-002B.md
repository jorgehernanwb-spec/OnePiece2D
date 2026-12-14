# LUFFY-SPECIAL-002B — Sprites base de Gomu Gomu no Gatling Gun

## Inventario

Se añadieron **18 PNG** y sus metadatos en `Assets/_Game/Art/Characters/Luffy/Specials/Gatling/`. Los nombres indican el lado anatómico de Luffy al mirar a la derecha. Ese lado se conserva al aplicar Flip X.

| Carpeta | PNG | Tamaño | Pivote desde abajo a la izquierda |
| --- | ---: | --- | --- |
| `Bodies/` | 4 | 320 × 384 | (160, 30) |
| `LeftArm/` | 6 | 400 × 80 | (12, 40) |
| `RightArm/` | 6 | 400 × 80 | (12, 40) |
| `LeftFist/` | 1 | 64 × 64 | (32, 32) |
| `RightFist/` | 1 | 64 × 64 | (32, 32) |

Los cuatro cuerpos conservan el sombrero en la espalda y la línea inferior de apoyo de `CombatIdle`: fila 353 medida desde arriba, con el suelo tras esa fila. `Gatling_Body_Prepare` y `Gatling_Body_Recover` reutilizan las poses 02 y 09 de Pistol con referencias Unity propias. `Gatling_Body_LeftLead` y `Gatling_Body_RightLead` se derivaron de la tercera pose de PunchA y PunchB, respectivamente. Se recortó el brazo delantero para dejar el hombro y conservar la torsión, el contrapeso posterior y la escala de los dibujos existentes.

Los 12 brazos son nuevos. Se dibujaron sus contornos, longitudes y trayectorias para cada mano y se adaptó el sombreado a la paleta de los sprites existentes. ImageGen integrado produjo dos muestras transparentes de antebrazos horizontales con contorno marrón oscuro, piel cálida y luces escalonadas. Las muestras aportaron el patrón de sombreado. El contorno y el anclaje de cada PNG se fijaron al rasterizar la pieza. Cada puño se recortó de su PunchA/B correspondiente y se cerró la línea de muñeca para obtener dos siluetas separadas. El arte fuente de Pistol y PunchA/B se conserva en su ubicación original.

## Exposiciones y colocación

| Intervalo desde la aceptación | Cuerpo | Capas visibles en la previsualización |
| --- | --- | --- |
| 0,00–0,16 s | `Prepare` | Pose completa con puños incorporados |
| Windup de golpes 1, 3, 5 y 7 | `LeftLead` | Brazo izquierdo `Short` y luego `Medium`, con puño izquierdo |
| Impact de golpes 1, 3, 5 y 7 | `LeftLead` | Brazo izquierdo `Long` y puño izquierdo |
| Windup de golpes 2, 4, 6 y 8 | `RightLead` | Brazo derecho `Short` y luego `Medium`, con puño derecho |
| Impact de golpes 2, 4, 6 y 8 | `RightLead` | Brazo derecho `Long` y puño derecho |
| 0,96–1,04 s | `RightLead` | Brazo derecho `Retract` y puño derecho |
| 1,04–1,20 s | `Recover` | Pose completa con puños incorporados |
| Desde 1,20 s | `CombatIdle` de referencia | Pose normal |

Las 19 exposiciones del diseño reutilizan los cuatro cuerpos. La lámina incluye la salida a `CombatIdle`; cada GIF añade muestras de `Medium` dentro de Windup para revisar el salto de escala. Las imágenes son compuestos de los PNG fuera de gameplay. [Diseño y ventanas de impacto](LUFFY-SPECIAL-002A.md)

Las coordenadas siguientes se miden en píxeles desde arriba en el lienzo corporal orientado a la derecha. Anclar el pivote del brazo en **(163,149)** para izquierdo y **(163,158)** para derecho. El centro del puño está en X `160 + alcance`. Su Y es el anclaje de hombro más el desplazamiento correspondiente. En `Long` el centro queda a 355 px del pivote del cuerpo, equivalente a 1,849 unidades a 192 PPU. La futura presentación puede usar el alcance lógico exacto de 1,85.

| Variante de brazo | Alcance X desde el pivote corporal | Desplazamiento Y izquierdo | Desplazamiento Y derecho | Uso |
| --- | ---: | ---: | ---: | --- |
| `Ready` | 53 | −1 | +2 | Alternativa de carga cuando se usen capas separadas |
| `Short` | 77 | −1 | +3 | Arranque del Windup |
| `Medium` | 205 | −3 | +9 | Extensión intermedia |
| `Long` | 355 | −6 | +16 | Máxima extensión en Impact |
| `Relay` | 164 | −3 | +7 | Variante para el brazo saliente durante el relevo |
| `Retract` | 96 | −2 | +4 | Recogida corta |

Al reflejar, aplicar Flip X a cada renderer y reflejar su posición X alrededor del pivote corporal. Mantener identidad de mano y posición Y. Las variantes `Ready` y `Relay` están en la lámina de extremidades. El compuesto muestra un solo par brazo–puño desplegado por vez. En 002C se debe resolver la oclusión del brazo saliente y del puño posterior incorporado al cuerpo antes de mostrar los dos pares juntos.

## Importación y revisión

**18/18 sprites verificados en Unity 6000.6.7f1** mediante una sonda de Editor en una copia temporal del proyecto. Se comprobó Sprite Single, tamaño, pivote, 192 PPU, filtro Point, alfa como transparencia, compresión desactivada y ausencia de mipmaps. El registro de importación no muestra errores relacionados con Gatling. En los compuestos sobre fondo oscuro se revisaron el apoyo, la unión de hombro y muñeca, y los puños a máxima extensión en los dos sentidos. [Registro de Unity](../Logs/LUFFY-SPECIAL-002B/Unity-import-Gatling.log)

- [Lámina de las 19 exposiciones en ambos sentidos y CombatIdle](../Logs/LUFFY-SPECIAL-002B/Gatling-lamina.png)
- [GIF hacia la derecha](../Logs/LUFFY-SPECIAL-002B/evidencia/Gatling-derecha.gif)
- [GIF con Flip X](../Logs/LUFFY-SPECIAL-002B/evidencia/Gatling-Flip-X.gif)
- [Lámina de variantes de brazo](../Logs/LUFFY-SPECIAL-002B/Gatling-variantes.png)

En **002C** queda conectar ambos pares al reloj de `LuffyGatlingGun`, probar el relevo con dos capas en PlayMode y ajustar su oclusión y la continuidad de muñeca a escala de juego. También queda verificar la limpieza al cancelar y la salida a `CombatIdle` en las escenas reales.

## Pruebas y Git

Esta etapa añadió recursos, metadatos y documentación. La comprobación de importación fue nueva. Los resultados globales **153/153 EditMode** y **156/156 PlayMode** son históricos de la revalidación funcional de Pistol (001D).

La rama sigue en `feature/alvida-boss` sobre `cfdebe0ec084b8fc7c1f069692b94f3efb0c6532`. Los recursos nuevos y este informe quedan locales junto al informe de 002A. La evidencia está en `Logs/`, ignorado por Git. El stash de Coby `94cc8cd` permanece intacto.
