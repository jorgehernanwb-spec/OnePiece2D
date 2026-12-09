# ALVIDA-012B — Reparación visual de Hit y Defeat

La revisión parte de GIT-012 (`01ebf085347d09efa1c0ae626603a024377ea0d1`). Se guardaron los doce PNG originales y se generaron láminas iniciales con Idle, la línea de cubierta y tres fondos antes de editar. El alcance queda en `Assets/_Game/Art/Characters/Alvida/ALVIDA-011/Hit/` y `Defeat/`.

## Correcciones aplicadas

| PNG | Cambio |
| --- | --- |
| `Hit_01.png`–`Hit_04.png` | Se desplazó cada pose 1 px hacia arriba para igualar la línea visible de apoyo de Idle, de la fila 36 a la 37 desde abajo. Se conservaron los 455 px de altura visible medidos con alfa ≥ 224, el calzado violeta y todos los píxeles visibles existentes en sus posiciones relativas. |
| `Hit_02.png` | Se recuperaron 3.199 píxeles del extremo del abrigo a partir de la misma pose en la lámina fuente. |
| `Hit_03.png` | Se recuperaron 835 píxeles del extremo del puño y su contorno a partir de la misma pose. |
| `Hit_04.png` | Se recuperaron 5.034 píxeles del lateral y 9.215 del pantalón, incluidos los huecos principales y algunos huecos pequeños cerrados. |
| `Defeat_01.png`–`Defeat_08.png` | Se redujo el resplandor del borde en 8.368 píxeles semitransparentes con un respaldo oscuro cercano. Se conservó íntegro el canal alfa, la geometría y la posición de las ocho poses. |

Para las recuperaciones de Hit se registró la lámina fuente por escala uniforme y traslación, usando los colores de las partes intactas de cada pose. Solo se copiaron muestras dentro de las zonas ausentes de la misma pose. Las áreas blancas existentes no se alteraron. La verificación comprobó que ningún píxel visible previo de Hit cambió de color o de alfa, una vez descontado el desplazamiento de 1 px. Se conservaron los lienzos de 768 × 512 px, 206 PPU y el pivote (384, 37). [Verificación por PNG](../Logs/ALVIDA-012B/verificacion-pixeles.csv)

## Defectos pendientes de redibujo

- **Hit.** Las suelas y la parte baja de la maza siguen cortadas. Las partes visibles en la lámina fuente caen por debajo de la cubierta al registrarlas en el PNG actual. Recuperarlas exige rehacer el apoyo de la pose o realinear la silueta completa. En el pantalón de 04 pueden quedar costuras finas en el límite de la recuperación. Aunque los cuatro cuadros tienen una altura próxima a `Idle_01` (458 px), Hit sigue teniendo cabeza y torso más anchos. El cambio de proporciones y el gesto de levantar la maza se perciben al volver a Idle.
- **Defeat.** La tercera bota de 05 figura también en el original y está unida al pantalón. La maza sale despedida en 04, desaparece en 05 y vuelve junto al cuerpo en 06. Para suavizar esos saltos hace falta partir de poses corregidas del arma y la pierna. En 08 la maza toca prácticamente la línea de cubierta y el cuerpo sigue viéndose elevado. Mover el sprite completo hundiría la maza. Quedan bordes que forman parte del dibujo opaco. `Defeat_08` conserva su posición y su función como pose final permanente.

## Comparaciones

| Secuencia | Fondos oscuro, claro y azul | Ciclo | Revisión de pose y Flip X |
| --- | --- | --- | --- |
| Hit | [Antes y después](../Logs/ALVIDA-012B/comparaciones/Hit-antes-despues.png) | [GIF con regreso a Idle](../Logs/ALVIDA-012B/comparaciones/Hit-antes-despues.gif) | [Empalme Hit_04 → Idle](../Logs/ALVIDA-012B/comparaciones/Hit-04-a-Idle-y-Flip-X.png) |
| Defeat | [Antes y después](../Logs/ALVIDA-012B/comparaciones/Defeat-antes-despues.png) | [GIF con pausa en la pose final](../Logs/ALVIDA-012B/comparaciones/Defeat-antes-despues.gif) | [Contacto con la cubierta en Defeat_08](../Logs/ALVIDA-012B/comparaciones/Defeat-08-apoyo-y-Flip-X.png) |

La revisión artística se hizo sobre composiciones de los PNG. El trabajo queda como reparación parcial, con las zonas indicadas pendientes de redibujo.

## Reanudación y pruebas

Al retomar el trabajo el 9 de diciembre de 2026, `feature/alvida-boss` seguía en `01ebf08`. El árbol de trabajo ya contenía `Hit_01.png` a `Hit_04.png`, `Defeat_01.png` a `Defeat_08.png` y este informe. Se conservaron los doce PNG. Solo se completó la documentación.

Los originales de la comparación coinciden con el commit de respaldo. Los PNG actuales coinciden byte a byte con la copia probada. La revisión del píxel confirmó **18.283 píxeles recuperados en Hit** y **8.368 ajustes de color en Defeat**, con el alfa de Defeat intacto. Se verificó el retorno a Idle con Flip X y que el remate válido con Bazooka mantiene `Defeat_08` como pose final.

Las dos suites completas de ALVIDA-012B ya habían terminado en Unity 6000.6.7f1 con código 0. Se recuperaron y verificaron sus resultados.

| Suite | Aprobadas | Fallidas | Omitidas | Informe |
| --- | ---: | ---: | ---: | --- |
| EditMode | 150/150 | 0 | 0 | [XML](../Logs/ALVIDA-012B/EditMode.xml) |
| PlayMode | 154/154 | 0 | 0 | [XML](../Logs/ALVIDA-012B/PlayMode.xml) |

Los clips, el Animator, los pivotes, los PPU, los 750 HP y las mecánicas de combate siguen intactos. El stash de Coby se conserva en `94cc8cd`. No se hizo commit, push, merge ni rebase.

## Siguiente etapa

Priorizar el redibujo de las suelas y la maza de Hit, y revisar `Defeat_05` a `Defeat_08` como un tramo continuo para corregir la pierna, el recorrido del arma y el apoyo final. Validar luego ambos empalmes en Game View con las mismas referencias de escala, pivote y cubierta.
