# ALVIDA-012C.1 — Reparación de Defeat

Revisión del 9 de diciembre de 2026 en `feature/alvida-boss`, a partir de `af7c9102fa1817aaed40c016d3ff4a44ce158505`. El árbol estaba limpio al iniciar y el stash de Coby `94cc8cd` sigue intacto. Se revisaron ALVIDA-011G, ALVIDA-012 y ALVIDA-012B. Los ocho cuadros de la comparación inicial coinciden con el respaldo y se compararon con `Idle_01` y las poses contiguas.

## Cambios realizados

- **Tercera bota de Defeat_05.** La lámina fuente muestra una tercera bota roja con suela propia y unida al pantalón. Es una duplicación del dibujo. Se repintó localmente esa zona como tela del pantalón, conservando la silueta y el alfa del cuerpo. Las dos botas restantes mantienen su color y su posición.
- **Maza de Defeat_04 a Defeat_06.** Se restituyó la maza ausente en `05` usando el arma aislada de `04`, girada 90° sin reescalado. El centro de referencia pasa de aproximadamente `(537,80)` en `04` a `(365,146)` en `05`, antes de aterrizar a la izquierda del cuerpo en `06`. Se recolocó la estela existente de `05` junto a la maza. La silueta del arma en el aterrizaje sigue siendo la del dibujo original.
- Solo cambió `Assets/_Game/Art/Characters/Alvida/ALVIDA-011/Defeat/Defeat_05.png`. Conserva el lienzo de 768 × 512, el pivote (384, 37), 206 PPU y el filtrado Point. Los otros siete PNG, los metadatos, el Animator, el clip de 1,68 s y el código coinciden con el respaldo.

## Pendiente artístico

- **Apoyo final de Defeat_08.** La cabeza de la maza llega a la línea de cubierta, mientras que el cuerpo conserva una separación visible. En la zona del cuerpo a la derecha de la maza, el último píxel con alfa de al menos 128 queda 24 px por encima de la línea del pivote en `07` y 20 px en `08`. La prueba de redibujo alteraba demasiado la silueta original. Se mantiene el cuadro base. Para corregirlo, conviene redibujar el apoyo de espalda y cadera entre `07` y `08`, definir el contorno de cabeza y piernas en la pose de reposo y conservar la maza en su posición. El mango y el abrigo se solapan, por lo que desplazar toda la pose hundiría el arma. En la pose final se distinguen dos botas.
- El último tramo del recorrido de la maza sigue siendo más rápido al caer hacia `06`. La corrección elimina su desaparición en `05`. En `03` la cabeza queda fuera de la silueta visible antes de que aparezca en el aire en `04`. Quedan contornos claros heredados visibles sobre azul y oscuro. La revisión visual sigue abierta.

## Comparaciones visuales

- [Estado inicial con Idle y los ocho cuadros](../Logs/ALVIDA-012C.1/comparaciones/Defeat-antes.png)
- [Antes y después sobre fondos oscuro, claro y azul](../Logs/ALVIDA-012C.1/comparaciones/Defeat-antes-despues.png)
- [Defeat_04 → 05 → 06 antes, después y Flip X](../Logs/ALVIDA-012C.1/comparaciones/Defeat-04-06.png)
- [Defeat_07 → 08 con línea de cubierta y Flip X](../Logs/ALVIDA-012C.1/comparaciones/Defeat-07-08.png)
- [GIF completo comparativo con pausa en la pose final](../Logs/ALVIDA-012C.1/comparaciones/Defeat-completo.gif)

Los archivos de revisión se guardan localmente en `Logs/`, ruta ignorada por Git. El GIF repite la secuencia para facilitar la comparación. En el juego, `Defeat_08` permanece visible hasta reiniciar el encuentro.

## Pruebas

Se ejecutaron ambas suites completas en Unity 6000.6.7f1. El PNG final coincide byte a byte con el de la copia de pruebas. La comparación por píxel confirmó que los cambios visibles se limitan al pantalón, la maza y la estela, con el alfa del cuerpo intacto.

| Suite | Resultado actual | Evidencia |
| --- | --- | --- |
| EditMode | 150/150 aprobadas | [XML](../Logs/ALVIDA-012C.1/validacion-final/EditMode.xml) |
| PlayMode | 154/154 aprobadas | [XML](../Logs/ALVIDA-012C.1/validacion-final/PlayMode.xml) |

EditMode confirmó la prioridad de Defeat y que su salida exige limpiar el estado de derrota. PlayMode comprobó que un Bazooka válido remata a Alvida cuando está Vulnerable, que un fallo permite reintentar y que tras la derrota no se mueve ni inicia Sweep. La misma prueba verificó `Defeat_08` tras otros 1,7 s, la orientación `flipX` y la vuelta a 750 HP al reiniciar el encuentro.
