# LUFFY-003 — Integración de animaciones de movimiento

## 1. Auditoría de los recursos

`PrototypeMovement` usa el controlador `Assets/_Game/Art/Characters/Luffy/Idle/Luffy_Idle_01.controller`. Sus estados Idle y Walk ya apuntaban a clips con curvas de sprite sobre el hijo `Visual`. Se conservaron esos clips y sus GUID. Los otros controladores y clips provisionales permanecen en el proyecto.

Los 14 PNG nuevos tienen lienzo de **320 × 384** y fondo transparente. Idle y Walk usan 192 PPU y tienen 27 filas transparentes bajo los pies. Los nuevos dibujos dejan entre 0 y 2 filas por debajo del primer píxel con alfa ≥ 128. Algunos nuevos fotogramas amplían la silueta. Por ejemplo, Jump llega a 215 píxeles de ancho y Land a 237 con el efecto de polvo, frente a 136 y 168 de los primeros cuadros Idle y Walk. Las poses nuevas también ocupan menos altura al flexionar o recoger las piernas. Las diferencias corresponden a los dibujos dentro del lienzo, que conservan la escala de importación en el juego.

## 2. Configuración y arquitectura

- Los 14 PNG nuevos se importan como **Sprite Single**, **192 PPU**, **Bilinear**, sin compresión. El pivote personalizado conserva el centro horizontal y coincide verticalmente con la base visible de cada fotograma. Se conservaron los PNG, sus GUID y los importadores de Idle y Walk.
- Los clips nuevos dibujan sobre `Visual` y colocan su pivote a la altura de la base local del collider, en Y = −0,90. Idle y Walk conservan su posición original y su pivote anterior. La escala del hijo visual es 1 también durante Crouch.
- `LuffyAnimation` publica `Walking`, `Grounded`, `Rising` y `Crouching` al Animator y orienta el sprite. `LuffyMotor` y `LuffyGroundCheck` siguen controlando la física y los contactos. Se conserva el collider reducido del agachado y la configuración de cámara, plataformas, límites y reaparición.

## 3. Clips y transiciones

| Clip | Comportamiento |
| --- | --- |
| `Luffy_Crouch` | C1 a C3 a 10 FPS. Mantiene C3 hasta soltar S o ↓. |
| `Luffy_CrouchRelease` | C4 a 10 FPS, seguido de Idle o Walk. |
| `Luffy_Jump` | J1 a J4 a 12 FPS. El impulso y las poses ascendentes se reproducen una vez. |
| `Luffy_Fall` | F1 a F3 a 10 FPS. Se activa al descender o dejar un borde y mantiene la última pose hasta el contacto. |
| `Luffy_Land` | L1 a L3 a 15 FPS. Tras unos 0,27 s vuelve a Idle o Walk. Un nuevo salto o agachado tiene prioridad. |

## 4. Inventario

- **Creados.** Cinco clips `.anim` y sus `.meta` bajo `Assets/_Game/Animations/Luffy`. Este informe.
- **Modificados.** `LuffyAnimation.cs`, el Animator Controller asignado a Luffy, los 14 `.png.meta` de los grupos nuevos y `PrototypeMovement.unity` para retirar dos campos de la presentación provisional.
- **Pruebas.** `Assets/_Game/Tests/EditMode/LuffySpriteAlignmentTests.cs` y `Assets/_Game/Tests/PlayMode/LuffyMovementTests.cs`.

## 5. Resultados

- Unity 6000.6.7f1 aprobó **26/26 casos EditMode y 13/13 PlayMode** en una copia temporal con los archivos entregados, sin errores C#. Las suites incluyen las regresiones de B-01, LUFFY-001 y LUFFY-002.
- EditMode comprobó el importador y la alineación del pivote contra los píxeles visibles en los 14 PNG. PlayMode comprobó Idle/Walk, Crouch sostenido y salida C4, Jump → Fall → Land → Idle y Fall desde un borde con retorno a Walk. Se midió también que la escala permaneciera en 1 y que los pies coincidieran con la base del collider durante las poses verificadas.
- Se inspeccionaron PNG de las poses nuevas. El color, la silueta y la fluidez percibida en la vista Game quedan pendientes de comprobación interactiva.

## 6. Validación manual

1. Abre `PrototypeMovement` en Unity y pulsa **Play**. Camina con **A/D** o **←/→** y suelta el control para revisar Idle, Walk y la orientación en ambos sentidos.
2. Mantén **S** y luego **↓**. Luffy debe flexionar las rodillas, sostener la pose con los pies en el suelo y ponerse de pie al soltar. Durante la pose, comprueba en el Inspector que el collider se acorte y que `Visual` conserve escala (1, 1, 1).
3. Pulsa **Espacio** en una cubierta plana. Comprueba el impulso, el cambio a Fall cerca del ápice y el retorno a Idle o Walk al tocar el mismo nivel.
4. Baja caminando de la plataforma superior hacia la cubierta inferior. Comprueba que Fall aparezca al dejar el borde y que Land sostenga la pose baja antes de recuperar la postura.
5. Revisa especialmente la silueta ancha del aterrizaje con polvo y el cambio a Idle o Walk. El acabado visual de las transiciones en Game queda pendiente de revisión interactiva.

## 7. Revisión de impacto según desnivel

Land se reproducía en todos los contactos desde el aire. La pose más baja, L2, aparecía durante un fotograma a 15 FPS, unos 0,067 s. Las salidas desde Land hacia un nuevo salto, caída o agachado podían ejecutarse antes de completar la recuperación.

Ahora `LuffyAnimation` mide la diferencia entre la última posición vertical con apoyo y la posición del nuevo apoyo. El borde inferior del collider tiene el mismo offset de pie y agachado, por lo que la diferencia equivale al desnivel entre superficies. La medición se hace después del motor y de la reaparición y se evalúa una vez por recuperación de apoyo. El evento de reaparición cancela cualquier impacto y descarta la altura anterior.

| Parámetro en el Inspector de Luffy Animation | Valor inicial |
| --- | --- |
| High Drop Threshold | **1,20 unidades** de desnivel descendente. |
| Impact Hold Duration | **0,20 s** de pose L2. Ajusta proporcionalmente el ritmo del clip. La secuencia completa dura **0,40 s** con el valor inicial. |

- Salto o caída con desnivel inferior al umbral regresa directamente a Idle, Walk o Crouch según el estado del motor. La altura máxima del salto no interviene.
- Un desnivel igual o mayor activa una sola secuencia **L1 → L2 sostenida → L3**. Las salidas de Land esperan el final del clip. El motor mantiene el control durante la secuencia y Crouch sigue siendo una acción independiente. Los fotogramas se anclan a los pies a escala (1, 1, 1).
- Archivos modificados en esta revisión: `LuffyAnimation.cs`, el controlador existente `Luffy_Idle_01.controller`, `Luffy_Land.anim`, `LuffyMovementTests.cs` y este informe. Se conservaron los GUID y los fotogramas originales.

### Verificación manual de impacto

1. Desde una cubierta plana, salta verticalmente y luego repite manteniendo una dirección. Comprueba que, al volver a la misma superficie, la pose regrese a Idle o Walk sin la amortiguación profunda.
2. Desde la plataforma superior, baja caminando a la cubierta inferior. Repite saltando hacia la cubierta. Comprueba que Luffy flexione las rodillas, mantenga brevemente la pose baja y se incorpore, tanto con dirección pulsada como al detenerte.
3. Suelta los controles una vez en el suelo y verifica que la amortiguación no se repita. Después déjate caer por un hueco hasta reaparecer y comprueba que no haya impacto al recobrar el apoyo.
4. Ajusta los dos parámetros en Play para revisar su efecto. La comprobación visual interactiva queda pendiente.

### Resultados de la revisión

- Unity 6000.6.7f1 aprobó **26/26 EditMode y 15/15 PlayMode**, sin errores C#. Se ejecutaron las suites completas en una copia temporal con los mismos archivos entregados.
- Se comprobó un salto al mismo nivel sin impacto, un salto a una cubierta inferior, una caída desde un borde con retorno a Walk, duración de Land y de L2, alineación de pies, escala, avance horizontal durante la secuencia, ausencia de repeticiones y reaparición sin impacto. Pasaron las regresiones de B-01 y LUFFY-001 a LUFFY-003.
