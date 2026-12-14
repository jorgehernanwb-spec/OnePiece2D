# ALVIDA-011E — Reacción visual Hit de Alvida

Se importaron los cuatro PNG de `ALVIDA-011E_4_Sprites_Hit_Unity.zip` en `Assets/_Game/Art/Characters/Alvida/ALVIDA-011/Hit/`. Son RGBA de 768 × 512 px, con Sprite Single, Full Rect, Point, 206 PPU, alfa de origen, sin compresión ni mipmaps y pivote personalizado en (384, 37) px desde abajo a la izquierda. Los PNG conservan los bytes del paquete.

## Archivos

| Ruta bajo `Assets/_Game/` | Cambio |
| --- | --- |
| `Art/Characters/Alvida/ALVIDA-011/Hit/` | `Hit_01.png` a `Hit_04.png`, sus cuatro metadatos y el de la carpeta. |
| `Art/Characters/Alvida/ALVIDA-011/Alvida_Hit.anim` | Clip y metadato. Cuatro poses a 0,00, 0,15, 0,30 y 0,45 s, con duración total de 0,60 s, sin bucle ni eventos. |
| `Art/Characters/Alvida/AlvidaMovementPreview.controller` | Estado Hit con `ReactingToHit` y `HitTime`. Al terminar vuelve a Idle y permite que `Walking` retome la locomoción. |
| `Scripts/Enemies/AlvidaBoss.cs` | Notificación interna cuando un golpe ordinario reduce la salud sin activar una transición de fase. |
| `Scripts/Enemies/AlvidaAttackPresentation.cs` | Usa la notificación para reproducir Hit y decide cuándo retirarla. El prefab ya usa este componente. |
| `Tests/EditMode/AlvidaCombatAssetTests.cs` y `Tests/PlayMode/AlvidaBossTests.cs` | Verifican el clip, la importación, el reflejo, el regreso a Idle y las prioridades. |

## Prioridad visual

Hit se reproduce cuando Alvida pierde salud en Fase 1 o Fase 2 y el combate está en reposo. Otro golpe válido en esas condiciones vuelve a iniciar el clip. Si empieza un ataque, la fase de ataque toma prioridad. Los golpes recibidos durante ataques se muestran mediante la animación de ataque en curso y no quedan en cola. Una transición de fase, Vulnerable, Derrotada o un reinicio del encuentro retiran Hit. El clip usa el `SpriteRenderer.flipX` existente y solo anima el sprite.

La presentación no añade pausas, bloqueos, aturdimientos ni invulnerabilidad. Se conservan los 750 HP máximos, los perfiles de ataque, el daño, las hitboxes y la derrota por Bazooka cuando Alvida está vulnerable.

## Revisión visual

| Referencia | Altura visible a alfa ≥ 224 |
| --- | ---: |
| Idle_01 | 458 px |
| Walk_01 | 459 px |
| Sweep_01 | 439 px |
| Smash_08 | 420 px |
| Impact_06 | 439 px |
| Hit_01–04 | 455 px, incluidas las marcas de reacción |

Los cuatro Hit terminan en la misma fila visible, índice 36 desde abajo. La fila coincide con Walk y queda un píxel por debajo de Idle. El sombrero cabe dentro del lienzo en las cuatro poses. La comparación a 206 PPU muestra que Hit tiene una cabeza y un torso más anchos que Idle y Walk. El calzado sigue en rojo oscuro y la maza usa una cabeza redonda, como en Smash e Impact. El retorno desde Hit_04 a Idle hace visibles esas diferencias.

Quedan pendientes la reconstrucción de las suelas y de la base de la maza recortadas en la línea inferior, el borde derecho recto del abrigo en 02 y 04, el corte del puño en 03 y las zonas transparentes dentro del pantalón en 04. Se ve un filo claro adherido al contorno sobre fondo oscuro. La inspección del alfa encontró únicamente componentes grandes correspondientes al personaje y sus marcas de reacción. Los defectos visibles están unidos a esas formas o requieren recuperar píxeles ausentes. Por ello se mantuvo el arte original para evitar eliminar contorno o rellenar partes del personaje por aproximación. Queda pendiente la aprobación del arte en Game View.

- [Cuatro poses sobre fondo claro y oscuro](../Logs/ALVIDA-011E/Hit-dos-fondos.png)
- [Comparación con las cinco animaciones, retorno a Idle y Flip X](../Logs/ALVIDA-011E/Hit-comparacion-y-flip.png)
- [GIF del paquete](../Logs/ALVIDA-011E/ALVIDA-011E_Hit.gif)

## Pruebas y estado de Git

El 8 de diciembre de 2026 se ejecutaron ambas suites completas con Unity 6000.6.7f1 en una copia aislada. Ambas terminaron con código 0, sin omisiones ni casos inconclusos.

| Suite | Aprobadas | Fallidas | Informe |
| --- | ---: | ---: | --- |
| EditMode | 148/148 | 0 | [XML](../Logs/ALVIDA-011E/EditMode.xml) |
| PlayMode | 154/154 | 0 | [XML](../Logs/ALVIDA-011E/PlayMode.xml) |

PlayMode confirmó Hit ante daño ordinario, Flip X y el regreso a Idle. También confirmó que Sweep puede empezar durante la reacción y aplicar sus 16 HP, que Hit se reproduce tras el daño ordinario en Fase 2 y que se retira o queda suprimido durante transición, Vulnerable y Derrotada.

Los cambios quedan locales en `feature/alvida-boss` sobre `f36c129`. El stash de Coby sigue en `94cc8cd`. Se conservaron los clips, los ataques y los parámetros de movimiento de Alvida, así como los archivos de Luffy y Coby. No se hizo commit, push, merge ni rebase.
