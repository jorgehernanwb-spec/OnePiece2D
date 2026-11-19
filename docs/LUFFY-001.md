# LUFFY-001 — Movimiento 2D

## 1. Auditoría y alcance

El proyecto usa Unity 6000.6.7f1, Input System 1.20.1 y Unity Test Framework 1.8.0. `PrototypeMovement` ya contenía un único Luffy con `Transform`, `SpriteRenderer` y `Animator`. El controlador asignado era `Art/Characters/Luffy/Idle/Luffy_Idle_01.controller`, con un estado provisional que reproducía el clip Idle. Se verificaron cuatro sprites Idle y ocho Walk. El clip Idle tenía fotogramas; el clip provisional de Walk y los dos clips de `Animations/Luffy` resultaron vacíos.

Se conservó el clip Idle con sus referencias. Se completó el clip vacío de Walk con los ocho sprites importados a 12 FPS, en bucle, y se mantuvo su GUID. El controlador existente incorpora los estados Idle y Walk con transiciones inmediatas según el parámetro `Walking`.

## 2. Archivos y responsabilidades

| Archivo | Cambio |
| --- | --- |
| `Assets/_Game/Scripts/Player/LuffyInput.cs` | Lee las acciones globales Move, Jump y Crouch. Conserva cada pulsación de salto hasta el siguiente paso de física. |
| `Assets/_Game/Scripts/Player/LuffyMotor.cs` | Aplica velocidad horizontal y salto en `FixedUpdate`. Actualiza la dirección y reduce el alto del collider al agacharse, conservando la altura de los pies. |
| `Assets/_Game/Scripts/Player/LuffyGroundCheck.cs` | Usa los contactos del collider y la dirección de sus normales para distinguir un apoyo de una pared o un techo. |
| `Assets/_Game/Scripts/Player/LuffyAnimation.cs` | Actualiza el parámetro `Walking` y orienta el sprite mediante `SpriteRenderer.flipX`. |
| `Assets/_Game/Scripts/Game.Runtime.asmdef` | Referencia a `Unity.InputSystem`. |
| `Assets/_Game/Tests/EditMode/LuffyInputConfigurationTests.cs` | Dos casos para las asignaciones de Crouch. |
| `Assets/_Game/Tests/PlayMode/LuffyMovementTests.cs` | Cuatro casos con teclado simulado en la escena real. |
| `Assets/_Game/Tests/PlayMode/Game.Tests.PlayMode.asmdef` | Referencias a `Game.Runtime` y `Unity.InputSystem`. |
| `Assets/Settings/InputSystem_Actions.inputactions` | Agrega S y flecha abajo a `Player/Crouch`. Conserva las asignaciones previas. |
| `Assets/_Game/Art/Characters/Luffy/Idle/Luffy_Idle_01.controller` | Reutiliza el estado Idle y conecta el estado Walk. |
| `Assets/_Game/Art/Characters/Luffy/walk/New Animation.anim` | Completa el clip provisional que estaba vacío. |
| `Assets/_Game/Scenes/PrototypeMovement.unity` | Añade física y scripts al Luffy existente, y un suelo visible con `BoxCollider2D` estático. |
| `docs/LUFFY-001.md` | Documenta la auditoría, los cambios y las pruebas. |

Los seis scripts nuevos incluyen sus respectivos `.meta`. Se conservaron los GUID de la escena, el controlador, el clip y los sprites. La cámara y la iluminación de la escena se conservaron.

## 3. Prueba manual en Unity

1. Abre `Assets/_Game/Scenes/PrototypeMovement.unity` y pulsa **Play**. Si la escena ya estaba abierta durante la actualización, vuelve a cargarla desde disco.
2. Espera a que Luffy caiga sobre el suelo. Con **A/D** o **←/→**, comprueba que camine y mire hacia la dirección de movimiento. Al soltar la tecla vuelve a Idle.
3. Pulsa **Espacio** desde el suelo. Suelta y vuelve a pulsar durante el descenso. Luffy debe seguir cayendo. Tras aterrizar, una nueva pulsación permite saltar.
4. Mantén **S** o **↓** mientras estás en el suelo. El movimiento y el salto se suspenden y el collider se acorta. La pose Idle se comprime verticalmente sin levantar los pies. Al soltar la tecla, el collider y la pose recuperan su tamaño. El salto sigue usando Idle como representación provisional.
5. Para repetir desde la posición inicial, sal de Play y vuelve a entrar.

## 4. Validación automatizada

- EditMode comprueba la acción `Player/Crouch` y las dos asignaciones nuevas.
- PlayMode comprueba movimiento a ambos lados, orientación, salto, pulsación en el aire, aterrizaje, un nuevo salto tras aterrizar, transiciones Idle → Walk → Idle, y agachado con ambas teclas.
- Unity 6000.6.7f1 ejecutó las suites completas en una copia temporal con los mismos archivos entregados. EditMode aprobó 15 de 15 casos y PlayMode aprobó 5 de 5 casos, incluida la regresión completa de B-01. La ejecución final carece de errores C#.
- La primera importación detectó dos bindings en una sección incorrecta del JSON y se corrigió su ubicación. En la primera ejecución de PlayMode el editor en segundo plano descartaba el teclado simulado. Los cuatro casos pasaron al configurar y restaurar el comportamiento de foco desde el propio fixture.

## 5. Estado y pendientes

LUFFY-001 implementada y validada por pruebas automatizadas. La escena ya está configurada. Queda pendiente la comprobación visual interactiva del prototipo en la pestaña Game. LUFFY-002 requiere autorización.

## 6. Revisión de contacto visual, agachado y límites

### Diagnóstico

- Luffy tiene un Rigidbody2D dinámico con gravedad 2, rotación bloqueada, interpolación y detección continua. El collider mide 0,56 × 1,65, con offset Y de −0,075. Su borde inferior queda en Y local −0,90. Los contactos ascendentes ya detectaban el piso y la caída terminaba sobre el collider de la plataforma.
- Los 12 sprites de 320 × 384, con pivote inferior efectivo y 192 píxeles por unidad, tenían 27 filas transparentes bajo los pies. Los primeros píxeles visibles con alfa ≥ 128 estaban en Y local +0,140625, unos 1,041 por encima de la base física. El suelo usaba un sprite de interfaz. Ahora un color sólido ocupa toda su extensión visual para que el borde coincida con la superficie física en Y −1,15.
- S y flecha abajo activaban `Player/Crouch`, y el motor ya conservaba los pies del collider y bloqueaba caminar y saltar. `LuffyAnimation` carecía de una reacción visual al estado agachado.
- El suelo era finito, de −8,5 a +8,5, y la cámara ortográfica centrada en X = 0 con tamaño 5 muestra un ancho que depende de la relación de aspecto. El prototipo carecía de una restricción horizontal y de un umbral de caída.

### Cambios de la revisión

- `LuffyAnimation.cs` ajusta el hijo `Visual` en torno a la línea de los pies y lo comprime al 60 % al agacharse. En Idle y Walk solo cambió la ruta de la curva de sprites al hijo `Visual`. Se conservaron sus fotogramas, tiempos, referencias y GUID.
- `PrototypeMovement.unity` apunta a una textura opaca de 4 × 4 para el suelo, `Assets/_Game/Art/PrototypeFloor.png`, con su propio `.meta`. La cámara, la luz y los colliders existentes se conservaron.
- `Assets/_Game/Scripts/Player/PrototypeMovementBounds.cs` limita X después de que el motor aplique el movimiento. Por defecto permite X entre −7,7 y +7,7, acotado también a la vista con un margen de 0,65. Solo recorta la velocidad que llevaría al personaje fuera del área, así que se puede invertir la dirección de inmediato. En el Inspector, `Enforce Horizontal Limits` permite desactivar la restricción con la reaparición aún disponible.
- `Respawn Below Y` es −6 por defecto. Al cruzar ese umbral, Luffy reaparece en la posición inicial del objeto y se limpian la velocidad, el agachado, el apoyo y el salto pendiente. Se añadieron los metadatos de los archivos nuevos.

### Validación de la revisión

- EditMode agrega dos casos que comprueban la línea visible de los pies de todos los sprites. PlayMode agrega casos de alineación en el suelo, límites en ambos sentidos y reaparición, y amplía el caso de agachado para comprobar la pose, los pies y el bloqueo del salto.
- Unity 6000.6.7f1 ejecutó las suites completas en una copia temporal. EditMode aprobó 17 de 17 y PlayMode aprobó 8 de 8, incluida la regresión de B-01 y de LUFFY-001. Los 25 casos pasaron sin errores C#. La comprobación visual interactiva queda pendiente.

Para validar manualmente, espera a que Luffy aterrice y revisa que los pies coincidan con el borde superior del suelo. Mantén S o ↓ junto con una tecla horizontal y Espacio para comprobar la pose y el bloqueo. Camina hasta ambos límites y cambia de dirección. Para probar la reaparición, desmarca temporalmente `Enforce Horizontal Limits` durante Play, camina hasta caer de la plataforma y espera a que reaparezca.
