# LUFFY-SPECIAL-001C — Gomu Gomu no Pistol integrado

## Recuperación

El árbol local ya contenía los 21 PNG y sus metadatos, la presentación por capas, las referencias de las tres escenas con Pistol, las pruebas y las capturas indicadas abajo. Se contrastaron con los informes 001A y 001B y con el respaldo `258fa284bdec52466e2470e772f725fd14c883c9`. El respaldo ya incluía la lógica del ataque y el Animator de locomoción. Los cambios recuperados agregan la presentación; el Animator, sus clips y los prefabs conservan las versiones del respaldo.

En esta revisión se verificaron los archivos recuperados, las secuencias de cámara, los XML y el estado de Git. Los registros de cámara contienen las exposiciones 01 a 09 en ambas direcciones. También contienen el retorno a exposición 0 tras la recuperación y tras desactivar Pistol durante la extensión.

## Presentación

`LuffyPistolPresentation` muestra los 21 sprites de [001B](LUFFY-SPECIAL-001B.md) en tres renderers de cuerpo, brazo y puño. La presentación equivale al estado visual Pistol. Lee `PhaseChanged`, `PhaseProgress`, `Facing` y `Fist` del ataque existente, así que comparte su reloj y su alcance. El Animator existente mantiene el estado de locomoción debajo de la presentación. Al terminar o cancelar, `LuffyAnimation` oculta las capas de Pistol y devuelve el renderizado al cuerpo normal. El sombrero se mantiene en la espalda durante el ataque y al regresar inicialmente a CombatIdle.

Los valores de combate siguen siendo L, 22 HP, 3,20 unidades, 20 PE y 2 s de enfriamiento. El daño sigue procediendo de la hitbox existente durante 0,28–0,38 s. Los renderers creados en tiempo de ejecución carecen de colliders y el cambio no añade eventos de golpe. Los archivos del Animator y los clips existentes se conservan con sus referencias originales.

## Exposiciones

El tiempo se mide desde la aceptación del ataque. Las exposiciones se seleccionan dentro de cada fase según su progreso. El tick de física puede desplazar la observación de una frontera respecto de la marca nominal.

| Exposición | Inicio nominal | Fase | Capas visibles |
| --- | ---: | --- | --- |
| 01 | 0,00 s | Preparación inicial | Cuerpo |
| 02 | 0,10 s | Carga | Cuerpo |
| 03 | 0,18 s | Inicio de extensión | Cuerpo, brazo y puño 03 |
| 04 | 0,23 s | Extensión intermedia | Cuerpo, brazo y puño 04 |
| 05 | 0,28 s | Primer impacto | Cuerpo, brazo y puño 05 |
| 06 | 0,33 s | Impacto sostenido | Cuerpo, brazo y puño 06 |
| 07 | 0,38 s | Inicio de retracción | Cuerpo, brazo y puño 07 |
| 08 | 0,45 s | Retracción avanzada | Cuerpo, brazo y puño 08 |
| 09 | 0,52 s | Recuperación hasta 0,72 s | Cuerpo |

| Capa | Lienzo | Pivote desde abajo a la izquierda | Posición |
| --- | --- | --- | --- |
| Cuerpo | 320 × 384 | (160, 30) px | Altura de apoyo de CombatIdle, Y local −0,90 |
| Brazo | 672 × 64 | (12, 32) px | X ±3/192; Y del puño lógico |
| Puño | 64 × 64 | (32, 32) px | Centro en la posición del puño lógico |

Las tres capas usan 192 PPU y filtro Point. Se reflejan con `SpriteRenderer.flipX` y con el signo de los desplazamientos en X. El ancho del brazo se ajusta entre hombro y muñeca, con 8 px de solape con el puño. El cuerpo y el puño conservan su escala. La altura lógica queda 2,36 px por encima del eje de la lámina de 001B.

## Archivos

- Nuevo `LuffyPistolPresentation.cs` y su metadato en `Assets/_Game/Scripts/Player/`.
- `LuffyAnimation.cs` integra la presentación y su limpieza. `PistolPreview.cs` oculta el brazo esquemático mientras se ven los sprites.
- `PistolCombatPreview.unity`, `GatlingCombatPreview.unity` y `BazookaCombatPreview.unity` referencian los 21 sprites existentes.
- `LuffyPistolAssetTests.cs` comprueba las asignaciones e importación en las tres escenas. `LuffyPistolTests.cs` cubre aceptación, impacto en ambos sentidos, retracción, regreso a CombatIdle y cancelación.

## Evidencia visual

La prueba con gráficos usó la cámara de `PistolCombatPreview` durante PlayMode. Los GIF se compusieron con fotogramas sucesivos renderizados por Unity cada 0,02 s de tiempo de juego, a 600 × 360. Las láminas eligen un fotograma de cámara por exposición. La sonda se ejecutó únicamente en la copia temporal.

| Evidencia | Archivos |
| --- | --- |
| Ataque hacia la derecha y vuelta a CombatIdle | [GIF](../Logs/LUFFY-SPECIAL-001C/evidencia/Pistol-Derecha.gif) · [nueve exposiciones](../Logs/LUFFY-SPECIAL-001C/evidencia/Nueve-exposiciones-Derecha.png) · [impacto](../Logs/LUFFY-SPECIAL-001C/evidencia/Impacto-Derecha.png) |
| Ataque hacia la izquierda, Flip X y reacción de Alvida | [GIF](../Logs/LUFFY-SPECIAL-001C/evidencia/Pistol-Izquierda.gif) · [nueve exposiciones](../Logs/LUFFY-SPECIAL-001C/evidencia/Nueve-exposiciones-Izquierda.png) · [impacto](../Logs/LUFFY-SPECIAL-001C/evidencia/Impacto-Izquierda.png) |
| Desactivación durante la extensión | [GIF](../Logs/LUFFY-SPECIAL-001C/evidencia/Pistol-Cancelacion.gif) |
| Referencia artística montada con PNG en 001B | [Lámina de 001B](../Logs/LUFFY-SPECIAL-001B/Pistol-lamina.png) |

En ambas direcciones la cámara muestra el brazo unido al hombro y el puño completo. El puño llega a su alcance máximo en la exposición 05, al abrirse Impact, y se mantiene allí durante la 06. Los registros de cámara usan el inicio de la captura como origen y pueden incluir el tiempo previo a la aceptación. Por ejemplo, en la secuencia derecha se observó preparación a 0,02 s, impacto a 0,30 s y retracción a 0,40 s desde el inicio de la captura.

La alineación funciona en la escena aislada. Para una revisión artística posterior queda el cruce visual del brazo por delante de Coby al atacar hacia la derecha. Es una superposición de sprites en la escena de prueba. La prueba de alcance confirma que Coby no recibe el golpe.

## Pruebas y estado de Git

Resultados recuperados de las ejecuciones del 9 de diciembre de 2026 en Unity 6000.6.7f1, sobre una copia temporal del proyecto.

| Suite | Aprobadas | Fallos |
| --- | ---: | ---: |
| [EditMode](../Logs/LUFFY-SPECIAL-001C/EditMode.xml) | 153/153 | 0 |
| [PlayMode](../Logs/LUFFY-SPECIAL-001C/PlayMode.xml) | 156/156 | 0 |
| [PlayMode con cámara](../Logs/LUFFY-SPECIAL-001C/Captura.xml) | 3/3 | 0 |

Se comprobaron el consumo, el enfriamiento y el rechazo de entradas, el golpe de 22 HP a Alvida en sentido izquierdo, la ausencia de golpes repetidos, el alcance visual máximo durante Impact, el retorno a locomoción y la cancelación sin daño posterior. Las suites incluyen las pruebas existentes de los demás ataques.

El 10 de diciembre se intentó repetir EditMode y PlayMode. Unity salió con código 198 antes de iniciar las pruebas porque no encontró una licencia válida del Editor. El intento con gráficos devolvió el mismo error en ambas suites. Queda pendiente una corrida nueva con la licencia activa. [EditMode](../Logs/LUFFY-SPECIAL-001C/EditMode-revalidacion-grafica.log) · [PlayMode](../Logs/LUFFY-SPECIAL-001C/PlayMode-revalidacion-grafica.log)

El trabajo queda local en `feature/alvida-boss` sobre `258fa284bdec52466e2470e772f725fd14c883c9`. Se conservaron los 21 PNG con sus metadatos locales, los informes 001A y 001B y el stash de Coby `94cc8cd`. Las evidencias y los registros quedan en `Logs/`, ignorado por Git. No se prepararon cambios en el índice.
