# LUFFY-SPECIAL-003B — Sprites base de Gomu Gomu no Bazooka

## Inventario

Se crearon **16 PNG**, con metadatos propios, bajo `Assets/_Game/Art/Characters/Luffy/Specials/Bazooka/`. Los nombres de las extremidades indican el lado anatómico. El brazo izquierdo es el posterior en la pose de empuje.

| Carpeta | PNG | Dimensiones | Pivote desde abajo a la izquierda |
| --- | ---: | --- | --- |
| `Bodies/` | 4 | 320 × 384 | (160, 30) |
| `LeftArm/` | 4 | 736 × 112, salvo `Folded` de 752 × 112 | (96, 56), salvo `Folded` en (112, 56) |
| `RightArm/` | 4 | 736 × 112 | (96, 56) |
| `LeftPalm/` | 2 | 80 × 80 | (22, 40) |
| `RightPalm/` | 2 | 80 × 80 | (22, 40) |

Las cuatro poses mantienen la línea de apoyo de CombatIdle (fila 353 desde arriba). `Prepare`, `Charge` y `Thrust` se derivan del cuerpo de Pistol con sombrero a la espalda, retirando el puño posterior de contrapeso y ajustando torso y apoyos. Mantienen el mismo tren inferior entre sí. `Recover` reutiliza la salida de Pistol con sus manos incorporadas y una referencia Unity propia. Se ajustó la posición horizontal de los pies de las poses derivadas para acercarla a la guarda y limitar el desplazamiento en el último cambio.

Las ocho piezas de brazo tienen contornos y sombreado nuevos, con la paleta y el principio de unión de Pistol y Gatling. La variante `Folded` izquierda usa 16 píxeles adicionales detrás del hombro para dar margen a la curva recogida sin recortar el borde. El cambio de pivote conserva su punto de apoyo. Las cuatro palmas se derivaron de un atlas RGBA creado con ImageGen integrado. El encargo al generador fue un atlas 2 × 2 de manos abiertas, con muñeca entrando desde la izquierda, dedos hacia arriba, dos ángulos por mano, contorno marrón oscuro y piel cálida. Se ajustaron la paleta, las dimensiones y la posición de muñeca al extraer los cuatro sprites. Cada silueta conserva dedos abiertos y volumen.

## Anclajes

Las coordenadas en esta sección se miden desde **arriba a la izquierda** del lienzo corporal orientado a la derecha. El pivote de cuerpo corresponde a (160,354). Para convertir un anclaje a unidades relativas al pivote corporal se aplica `((X − 160)/192, (354 − Y)/192)`.

| Cuerpo | Hombro izquierdo | Hombro derecho |
| --- | --- | --- |
| Prepare | (126,143) | (150,159) |
| Charge | (121,143) | (146,159) |
| Thrust | (134,143) | (157,159) |
| Recover | Manos incorporadas | Manos incorporadas |

Los brazos tienen un pivote en el hombro y se prolongan 5 px más allá del anclaje de muñeca. La palma pivota en la muñeca y su borde se solapa unos píxeles con el brazo. Los extremos siguientes son los anclajes con los que se dibujó cada variante, usando Charge para `Folded` y Thrust para el resto.

| Variante | Muñeca izquierda (X,Y) | Muñeca derecha (X,Y) |
| --- | --- | --- |
| Folded | (39,181) | (122,195) |
| Start | (258,134) | (258,172) |
| Long | (719,129) | (719,170) |
| Retract | (474,135) | (474,170) |

En el empuje, el centro de contacto dibujado queda **17 px por delante de la muñeca**, y el centro de la palma llega a X **736**, equivalente a 576 px desde el pivote corporal y **3,00 unidades**. Las manos quedan separadas verticalmente 41 px en máxima extensión. En carga la palma posterior se desplaza hacia atrás para despejar el torso. Durante la salida ese desplazamiento de carga se retira antes del primer alcance útil. La guarda de recuperación oculta las dos capas temporales al tomar el cuerpo con manos incorporadas.

En la orientación izquierda se refleja X alrededor de 160 y se conserva Y. El par posterior se compone detrás del torso y el anterior por delante; la palma se dibuja sobre su brazo dentro de cada par. La futura integración debe reflejar el desplazamiento X una vez además de activar Flip X en el renderer. El pivote asimétrico de la palma mantiene su muñeca anclada.

## Once exposiciones y revisión

| Nº | Inicio | Cuerpo | Brazos y palmas |
| ---: | ---: | --- | --- |
| 01 | 0,00 s | Prepare | Recogida desde la guardia, palmas Load |
| 02 | 0,24 s | Charge | Ambos Folded, palmas Load |
| 03 | 0,42 s | Charge | Tensión con la mano posterior visible junto al sombrero |
| 04 | 0,50 s | Charge | Salida desde la carga, ancho lógico cero en ese tick |
| 05 | 0,52 s | Thrust | Ambos avanzan hacia Start, palmas Push, primer alcance útil |
| 06 | 0,54 s | Thrust | Ambos Start, palmas Push, extensión simultánea |
| 07 | 0,58 s | Thrust | Ambos Long y palmas Push alineadas hacia el objetivo |
| 08 | 0,66 s | Thrust | Salida de Long hacia Retract, mantienen ambas palmas |
| 09 | 0,76 s | Thrust | Ambos Retract, palmas Push |
| 10 | 0,86 s | Prepare | Cierra la recogida, palmas Load |
| 11 | 1,00 s | Recover | Guardia recuperada con manos en el cuerpo |

La salida de referencia a CombatIdle aparece a 1,16 s. Los tiempos proceden de [003A](LUFFY-SPECIAL-003A.md). Los GIF incluyen muestras cada 0,02 s. Para revisar la continuidad, los compuestos reevalúan la misma geometría de hombro a muñeca entre variantes. En 003C habrá que reproducir esas transiciones al seleccionar y transformar los PNG con el reloj real del ataque.

- [Lámina de las once exposiciones](../Logs/LUFFY-SPECIAL-003B/Bazooka-11-exposiciones.png) · [Ambos sentidos](../Logs/LUFFY-SPECIAL-003B/Bazooka-ambos-sentidos.png)
- [GIF hacia la derecha](../Logs/LUFFY-SPECIAL-003B/evidencia/Bazooka-Derecha.gif) · [GIF con Flip X](../Logs/LUFFY-SPECIAL-003B/evidencia/Bazooka-Flip-X.gif)
- [CombatIdle y apoyo de las cuatro poses](../Logs/LUFFY-SPECIAL-003B/Bazooka-apoyo.png) · [Detalle de hombros, muñecas y palmas en ambos sentidos](../Logs/LUFFY-SPECIAL-003B/Bazooka-detalles.png) · [Máxima extensión](../Logs/LUFFY-SPECIAL-003B/Bazooka-extension-maxima.png)

La revisión fuera de gameplay distingue las dos palmas abiertas a máxima extensión y muestra las uniones de hombro y muñeca en ambos sentidos. La comprobación de alfa no encontró recortes en los bordes de los 16 PNG finales. En carga, el sombrero tapa parte de la mano posterior de forma intencional. En 003C queda validar la oclusión con Alvida y el relevo de cuerpos durante PlayMode, en particular la transición de Folded a Start y la restauración del renderer normal al cancelar.

## Importación y Git

La comprobación se hizo con Unity **6000.6.7f1**, en una copia temporal de la sesión habitual de Windows. Se verificaron **16/16** Sprite Single de **192 PPU**, filtro Point, alfa como transparencia, compresión desactivada, sin mipmaps y con las medidas y pivotes de la tabla. Los PNG y metadatos de la copia importada coincidieron byte por byte con los del proyecto. El registro no muestra errores de importación de Bazooka. La sonda se retiró de la copia de Unity. Los compuestos y GIF anteriores son evidencia artística. [Registro de importación final](../Logs/LUFFY-SPECIAL-003B/Unity-import-Bazooka-validado.log)

Los resultados globales **155/155 EditMode** y **159/159 PlayMode** corresponden a 002C. En esta etapa se añadieron solo los recursos, sus metadatos, este informe y evidencias locales en `Logs/`. La rama sigue en `feature/alvida-boss` sobre `c15eeda63b6c2fd677a2a227a12ee00036de8422`, con el informe de 003A y el stash de Coby `94cc8cd` conservados.
