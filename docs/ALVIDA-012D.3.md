# ALVIDA-012D.3 — Continuidad artística de Hit

Se trabajó en `feature/alvida-boss` sobre el respaldo GIT-014 `7297f26`. Los cuatro cuadros previos se copiaron fuera de `Assets` antes de editar. `Hit_01.png` y `docs/ALVIDA-012D.2.md` conservan sus cambios locales. El stash de Coby `94cc8cd` sigue intacto.

## Correcciones integradas

| Fotograma | Corrección |
| --- | --- |
| `Hit_02.png` | Cabeza redonda completa a la izquierda, algo más baja que en `01`. Se reorientó el mango, se ajustaron los dedos y se dio volumen violeta a las punteras. |
| `Hit_03.png` | Cabeza completa delante del pantalón. Se ajustó el escorzo y la unión del mango con el puño mientras el brazo cruza el cuerpo. Se recuperó el contorno de ambas punteras. |
| `Hit_04.png` | Cabeza redonda completa de regreso al lado izquierdo, con una unión continua entre mango, mano y manga. Se retocaron ambas punteras. |

Se compusieron las zonas redibujadas sobre cada pose original. `Hit_01` sirvió para la escala y el aspecto de la maza, `Smash_08` para la cabeza redonda, `Sweep_01` para el agarre e `Idle_01` para el calzado, el apoyo y la pose de regreso. Los cuatro PNG conservan resolución de 768 × 512, 206 PPU, pivote (384, 37) y apoyo en la fila 474. La comprobación del alfa encontró cero píxeles por debajo de esa fila. El clip de 0,60 s, su Animator y el código permanecen intactos.

## Candidatos y pendientes

Los redibujos completos de `02`–`04` quedaron fuera de `Assets`. Sus suelas llegaban a la fila 478. Para la integración se usaron solo las áreas necesarias, y se ajustó cada suela dentro de su zona. La primera composición de `04` dejaba un corte en la muñeca. Se descartó ese encaje y se incorporó la manga junto con la mano.

Las cabezas ya se leen completas en los cuatro cuadros. Queda un salto de posición de la maza al pasar de `03` a `04`, cuando vuelve del centro al lado del cuerpo sin pose intermedia. En `04 → Idle` siguen visibles el cambio entre cabeza redonda y alargada, la elevación del agarre y diferencias de proporción entre ambas poses. Persisten bordes claros heredados en algunas zonas fuera del redibujo. La aprobación visual de la secuencia sigue abierta.

## Comparaciones

- [Estado inicial](../Logs/ALVIDA-012D.3/comparaciones/Hit-antes.png) y [antes y después sobre fondos oscuro, claro y azul](../Logs/ALVIDA-012D.3/comparaciones/Hit-antes-despues.png)
- [Hit_01 → Hit_02](../Logs/ALVIDA-012D.3/comparaciones/01-02.png), [Hit_02 → Hit_03](../Logs/ALVIDA-012D.3/comparaciones/02-03.png) y [Hit_03 → Hit_04](../Logs/ALVIDA-012D.3/comparaciones/03-04.png)
- [Hit_04 → Idle](../Logs/ALVIDA-012D.3/comparaciones/04-Idle.png) y [secuencia completa con Flip X](../Logs/ALVIDA-012D.3/comparaciones/Hit-Flip-X.png)
- [GIF de cuatro cuadros a 0,15 s por cuadro, 0,60 s por ciclo](../Logs/ALVIDA-012D.3/comparaciones/Hit-015s.gif)

## Pruebas

Se ejecutaron ambas suites completas en Unity 6000.6.7f1 sobre una copia con los cuatro PNG verificados por SHA-256. EditMode aprobó 150/150 e incluyó los cuatro sprites en los tiempos del clip y la prioridad de Defeat. PlayMode aprobó 154/154 e incluyó reacción al daño, Flip X, retorno a Idle, prioridad de los estados de combate y remate mediante un impacto real de Bazooka.

[EditMode XML](../Logs/ALVIDA-012D.3/EditMode.xml) · [PlayMode XML](../Logs/ALVIDA-012D.3/PlayMode.xml)

## Git

Esta etapa aporta `Hit_02.png`, `Hit_03.png`, `Hit_04.png` y este informe. El árbol también contiene `Hit_01.png` y los informes `ALVIDA-012D.1.md` y `ALVIDA-012D.2.md` de etapas anteriores. Los cambios quedan locales en `feature/alvida-boss`.
