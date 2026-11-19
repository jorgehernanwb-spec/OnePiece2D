# LUFFY-002 — Cámara y plataformas 2D

## 1. Auditoría y alcance

La escena se validó con Unity 6000.6.7f1. LUFFY-001 usaba una cámara ortográfica estática de tamaño 5, un suelo de 17 unidades y límites de movimiento derivados del viewport. El Rigidbody2D de Luffy ya tenía interpolación y detección continua. El motor aplicaba el movimiento y el salto en pasos de física, y la detección verificaba que el contacto tuviera una normal ascendente. Se revisaron también la entrada, la orientación mediante sprite y la pose provisional al agacharse. La base de regresión era de 17 casos EditMode y 8 PlayMode.

## 2. Arquitectura

- **Player.** `LuffyMotor`, `LuffyInput`, `LuffyGroundCheck` y `LuffyAnimation` conservan sus responsabilidades. Caminar sigue a 4 unidades/s y saltar usa la misma velocidad y gravedad. `PrototypeMovementBounds` aplica límites fijos del mundo y publica un evento al reaparecer.
- **Camera.** `FollowCamera2D` sigue al personaje interpolado en `LateUpdate`. Usa suavizado por eje, zona muerta y un rectángulo que contiene todo el viewport. Durante el salto conserva la referencia vertical anterior. Al confirmar un apoyo a otra altura, ajusta Y suavemente. Al reaparecer se centra de inmediato dentro de los límites para que Luffy vuelva a estar visible.
- **Escenario.** `Prototype Geometry` agrupa la cubierta inicial y las instancias de `PrototypePlatform`, que combinan un sprite provisional opaco con un `BoxCollider2D` sólido. Hay tres tramos de piso y dos huecos de 1,2 unidades. Al centro hay tres plataformas con superficies en −0,35, 0,45 y 1,25, por encima del piso en −1,15. Es posible subirlas y regresar. El prefab reutiliza la textura del prototipo.

## 3. Parámetros configurables

| Componente | Parámetro | Valor inicial |
| --- | --- | --- |
| Follow Camera 2D | World Bounds | X de −10 a 36, Y de −4,8 a 7,2 |
| Follow Camera 2D | Dead Zone | Semiancho 1,4 y semialto 0,35 |
| Follow Camera 2D | Follow Offset | X 0, Y 0,3 |
| Follow Camera 2D | Horizontal / Vertical Smooth Time | 0,22 s / 0,50 s |
| Camera | Orthographic Size | 5. Si la relación de aspecto exige más ancho que el mundo, el tamaño se reduce lo necesario para contener el encuadre. |
| Prototype Movement Bounds | Horizontal Limits | X de −9,5 a 35,5, independiente de la cámara |
| Prototype Movement Bounds | Enforce Horizontal Limits | Activado |
| Prototype Movement Bounds | Respawn Below Y | −6. El punto de reaparición es la posición inicial de Luffy en la escena. |

## 4. Archivos creados y modificados

| Archivo | Cambio |
| --- | --- |
| `Assets/_Game/Scripts/Camera/FollowCamera2D.cs` | Nuevo componente de seguimiento. Se añadió el `.meta` del script y de su carpeta. |
| `Assets/_Game/Scripts/Player/PrototypeMovementBounds.cs` | Límites de mundo y evento de reaparición. |
| `Assets/_Game/Prefabs/PrototypePlatform.prefab` | Nuevo prefab reutilizable con su `.meta`. |
| `Assets/_Game/Scenes/PrototypeMovement.unity` | Cámara configurada y escenario ampliado. |
| `Assets/_Game/Tests/EditMode/Game.Tests.EditMode.asmdef` | Referencia a `Game.Runtime`. |
| `Assets/_Game/Tests/EditMode/FollowCamera2DTests.cs` | Cinco casos de zona muerta y encuadre. Incluye su `.meta`. |
| `Assets/_Game/Tests/PlayMode/LuffyMovementTests.cs` | Casos de seguimiento, cruce del primer hueco, ascenso, retorno y caída. |
| `docs/LUFFY-002.md` | Auditoría, configuración y validación. |

## 5. Validación

- Unity 6000.6.7f1 descubrió y aprobó 22 de 22 casos EditMode y 11 de 11 casos PlayMode en una copia temporal. Los 33 casos incluyen toda la regresión de B-01 y LUFFY-001. Ambas ejecuciones finalizaron con código 0 y sin errores C#.
- La primera prueba de ascenso arrancaba demasiado cerca del lateral sólido. Se ajustó el punto de despegue y se repitieron las suites con el movimiento y la geometría existentes.
- Los casos nuevos verifican la zona muerta, el encuadre completo dentro del rectángulo, el cruce a otra zona visible, el ascenso a las tres plataformas y el regreso a la anterior. También comprueban la caída por un hueco y la reaparición del personaje con la cámara centrada.

### Prueba manual

1. Abre `PrototypeMovement` y pulsa **Play**. Camina a la derecha y salta con **Espacio** mientras mantienes la dirección al llegar al primer hueco.
2. En la cubierta central, salta hacia la derecha aproximadamente 1,3 unidades antes del lateral de cada plataforma. Esto deja espacio para que los pies superen el borde sólido durante el ascenso. Vuelve a la plataforma anterior caminando hacia la izquierda.
3. Comprueba que la cámara avance suavemente al caminar, conserve la altura durante un salto sobre el mismo piso y suba al aterrizar en las plataformas. Cambia la relación de aspecto de la vista Game para comprobar el encuadre.
4. Déjate caer por un hueco. Verifica que Luffy vuelva al punto inicial y la cámara lo encuadre. Prueba ambos extremos del escenario y comprueba que puedes invertir la dirección.

## 6. Pendientes

- Revisión interactiva del tacto de cámara y presentación del prototipo.
- Tarea de animaciones futura. Faltan los sprites y transiciones de salto, caída y aterrizaje. Se conserva la compresión visual provisional del agachado al 60 % hasta disponer de una pose específica.
- Las siete zonas definitivas y LUFFY-003 quedan fuera de esta tarea.
