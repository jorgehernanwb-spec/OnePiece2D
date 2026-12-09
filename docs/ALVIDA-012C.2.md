# ALVIDA-012C.2 — Reparación visual de Hit

Se trabajó en `feature/alvida-boss`, sobre `af7c910`, con los cambios locales de `Defeat_05.png` y `docs/ALVIDA-012C.1.md` presentes desde el inicio. Se conservaron ambos archivos y el stash de Coby `94cc8cd`. Antes de editar se respaldaron los cuatro cuadros Hit y se generó la lámina con `Idle_01`. La revisión usó la documentación ALVIDA-011E, ALVIDA-012 y ALVIDA-012B, las poses de referencia de Walk, Sweep, Smash e Impact y la lámina fuente de cada cuadro Hit.

## Reparaciones aplicadas

| PNG en `Assets/_Game/Art/Characters/Alvida/ALVIDA-011/Hit/` | Reparación |
| --- | --- |
| `Hit_01.png` | Perfil inferior de ambas suelas y borde de las puntas en violeta oscuro. |
| `Hit_02.png` | Perfil inferior de ambas suelas. Se conservó el extremo del abrigo recuperado en ALVIDA-012B. |
| `Hit_03.png` | Perfil inferior de ambas suelas. Se conservó el puño recuperado en ALVIDA-012B. |
| `Hit_04.png` | Perfil inferior de ambas suelas, con el borde izquierdo protegido donde se solapa con la maza. Se cerraron cuatro discontinuidades en el pantalón y sus costuras, con 388 píxeles repuestos desde la misma pose de referencia. |

La reparación de suelas se limita a las ocho filas inferiores del dibujo. Se conserva la línea de apoyo de los cuatro cuadros, la altura visible de 455 px con alfa ≥ 224 y la abertura natural entre las piernas. Se mantienen los lienzos de 768 × 512, los metadatos, 206 PPU, el pivote (384, 37), el clip de 0,60 s y las referencias del Animator.

## Pendiente artístico

- **Calzado.** Se define mejor el borde que apoya sobre la cubierta. La puntera y el volumen de la suela siguen bajos respecto de la lámina fuente. El solape de la bota izquierda con la maza en `04` precisa redibujo conjunto para recuperar su silueta completa.
- **Maza.** El mango sigue conectado a la mano. La parte inferior de la cabeza de la maza está truncada en los cuatro cuadros, en especial en `03`, donde cruza frente a las piernas. En la lámina fuente esa parte sobresale por debajo del apoyo actual. Hace falta redibujar el ángulo del arma y su unión con el mango para recuperar la cabeza y respetar la cubierta.
- **Laterales y proporciones.** Las recuperaciones de `02`–`04` de ALVIDA-012B se mantuvieron. Quedan tramos duros y bordes claros heredados. Aunque la altura total es parecida a Idle, la cabeza y el torso conservan proporciones distintas. En `04 → Idle` también cambia de forma visible el agarre de la maza. Resolverlo exige redibujar las poses.

## Comparaciones visuales

- [Estado inicial con Idle](../Logs/ALVIDA-012C.2/comparaciones/Hit-antes.png)
- [Antes y después sobre fondos oscuro, claro y azul](../Logs/ALVIDA-012C.2/comparaciones/Hit-antes-despues.png)
- [Detalle de suelas y pantalón](../Logs/ALVIDA-012C.2/comparaciones/Hit-detalle-suelas.png)
- [Cuatro cuadros en ambas orientaciones](../Logs/ALVIDA-012C.2/comparaciones/Hit-cuatro-cuadros-y-Flip-X.png)
- [Hit_04 → Idle y Flip X](../Logs/ALVIDA-012C.2/comparaciones/Hit-04-a-Idle-y-Flip-X.png)
- [GIF comparativo de los cuatro cuadros](../Logs/ALVIDA-012C.2/comparaciones/Hit-completo.gif)

Las comparaciones se guardan localmente en `Logs/`, ruta ignorada por Git.

## Pruebas

Se ejecutaron las dos suites completas en Unity 6000.6.7f1. Los cuatro PNG de la copia probada coinciden byte a byte con los del proyecto.

| Suite | Resultado actual | Evidencia |
| --- | --- | --- |
| EditMode | 150/150 aprobadas | [XML](../Logs/ALVIDA-012C.2/EditMode.xml) |
| PlayMode | 154/154 aprobadas | [XML](../Logs/ALVIDA-012C.2/PlayMode.xml) |

PlayMode confirmó la reacción Hit ante daño ordinario, el Flip X y el retorno a Idle. También aprobó las pruebas de prioridad de ataques y estados del encuentro sobre Hit y de derrota mediante un impacto real de Bazooka. El código y los demás recursos de combate permanecen intactos.
