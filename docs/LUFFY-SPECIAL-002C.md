# LUFFY-SPECIAL-002C — Integración de Gomu Gomu Gatling Gun

## Arquitectura

`LuffyGatlingPresentation` referencia los 18 sprites de 002B en `GatlingCombatPreview` y `BazookaCombatPreview`. Crea cinco `SpriteRenderer` hijos directos de Luffy, uno para el cuerpo y un par brazo–puño por mano. `SpecialSpriteLayers` extrae de Pistol la creación y colocación de capas, incluidos material, color, Sorting Layer, orden y Flip X. `LuffyAnimation` coordina la presentación de un solo especial a la vez y oculta el renderer normal durante el ataque. Gatling y Pistol conservan sus propios lectores de fases. El Animator sigue gestionando la locomoción y el sombrero al terminar. No se añadieron clips ni estados al Animator.

El cuerpo se dibuja a Y local −0,90 con 320 × 384 px, 192 PPU y pivote (160,30 px). Cada brazo gira sobre su pivote (12,40 px) y se escala en X. El puño conserva su escala y se coloca en la muñeca. Se usa el solape dibujado del puño con el extremo del brazo para mantener la unión, y un giro pequeño del brazo compensa la pendiente entre hombro y muñeca. En Impact se toma el extremo frontal de `ImpactArea` como centro horizontal del puño y la altura del rectángulo como su centro vertical. A máxima extensión los centros quedan a ±1,85 unidades y a Y local +0,20 para el izquierdo o +0,04 para el derecho.

Los hombros se sitúan a X local ±3/192, con Y local calculada a partir de las filas 149 y 158 de los cuerpos. El cuerpo usa el orden de `Visual`; brazo y puño activos usan +1 y +2; brazo saliente y puño saliente usan −2 y −1. Durante los primeros dos tercios de Windup, desde el golpe 2, el brazo saliente se retrae y se atenúa detrás del cuerpo mientras el siguiente se extiende delante. Ambos pares se orientan con `flipX` y reflejan sus posiciones en X, con la rotación del brazo compensada por el sentido. El sentido se lee del ataque aceptado y no cambia la identidad anatómica de cada mano.

El panel de `GatlingPreview` conserva la fase y el contador y oculta el rectángulo de diagnóstico mientras se presenta el arte. [Recursos e importación](LUFFY-SPECIAL-002B.md) · [Presentación](../Assets/_Game/Scripts/Player/LuffyGatlingPresentation.cs)

## Sincronización

`LuffyGatlingGun` valida I en el siguiente paso de física y conserva el sentido al aceptar. Requiere suelo, motor activo, permiso de especiales, energía y enfriamiento disponibles, desbloqueo y propiedad del ataque. La guardia solicitada o el agachado impiden iniciar. El reloj de presentación usa `PhaseChanged`, `PhaseProgress`, `Punch`, `Arm` y `ImpactArea`. La selección se actualiza en la entrada de fase y la colocación se refresca en `LateUpdate`.

Cada `Impact` abre una ventana física de 0,04 s. En el paso de 0,02 s se muestrea al iniciar y en el siguiente tick. `PhaseChanged` se emite antes del primer muestreo. `AttackHitbox` deduplica cada receptor durante el golpe, incluso si tiene varios colliders. El alcance de 1,85, los 5 HP por golpe, los 35 PE, los 4 s de enfriamiento y la duración de 1,20 s son los valores existentes. [Reloj del ataque](../Assets/_Game/Scripts/Combat/LuffyGatlingGun.cs) · [Diseño y auditoría](LUFFY-SPECIAL-002A.md)

| Exposición | Tiempo desde aceptación | Fase | Brazo activo y puño | Brazo saliente | Ventana relacionada |
| ---: | --- | --- | --- | --- | --- |
| 01 | 0,00–0,16 | Preparation | Guarda, puños en el cuerpo | — | — |
| 02 | 0,16–0,22 | Windup 1 | Izquierdo, carga → máxima | — | 0,22–0,26 |
| 03 | 0,22–0,26 | Impact 1 | Izquierdo, máxima | — | 0,22–0,26 |
| 04 | 0,26–0,32 | Windup 2 | Derecho, carga → máxima | Izquierdo, retrae | 0,32–0,36 |
| 05 | 0,32–0,36 | Impact 2 | Derecho, máxima | — | 0,32–0,36 |
| 06 | 0,36–0,42 | Windup 3 | Izquierdo, carga → máxima | Derecho, retrae | 0,42–0,46 |
| 07 | 0,42–0,46 | Impact 3 | Izquierdo, máxima | — | 0,42–0,46 |
| 08 | 0,46–0,52 | Windup 4 | Derecho, carga → máxima | Izquierdo, retrae | 0,52–0,56 |
| 09 | 0,52–0,56 | Impact 4 | Derecho, máxima | — | 0,52–0,56 |
| 10 | 0,56–0,62 | Windup 5 | Izquierdo, carga → máxima | Derecho, retrae | 0,62–0,66 |
| 11 | 0,62–0,66 | Impact 5 | Izquierdo, máxima | — | 0,62–0,66 |
| 12 | 0,66–0,72 | Windup 6 | Derecho, carga → máxima | Izquierdo, retrae | 0,72–0,76 |
| 13 | 0,72–0,76 | Impact 6 | Derecho, máxima | — | 0,72–0,76 |
| 14 | 0,76–0,82 | Windup 7 | Izquierdo, carga → máxima | Derecho, retrae | 0,82–0,86 |
| 15 | 0,82–0,86 | Impact 7 | Izquierdo, máxima | — | 0,82–0,86 |
| 16 | 0,86–0,92 | Windup 8 | Derecho, carga → máxima | Izquierdo, retrae | 0,92–0,96 |
| 17 | 0,92–0,96 | Impact 8 | Derecho, máxima | — | 0,92–0,96 |
| 18 | 0,96–1,04 | Recovery | Derecho, retracción final | — | — |
| 19 | 1,04–1,20 | Recovery | Guarda, puños en el cuerpo | — | — |

En Windup el centro del puño activo avanza desde 53 px respecto del pivote de cuerpo hasta el alcance lógico. El brazo saliente retrocede desde el alcance máximo hacia 96 px y se oculta antes del siguiente impacto. El tercero inicial de Recovery retrae el último brazo; lo que resta de Recovery usa el cuerpo de guarda. `Idle`, la desactivación y la destrucción limpian las capas temporales. Gatling conserva las reglas de cancelación existentes por derrota, respawn, pérdida de permiso, suelo, motor activo o propiedad del especial. Al terminar se devuelve el renderer original y el Animator retoma la locomoción compatible.

## Archivos

- Nuevos `LuffyGatlingPresentation.cs` y `SpecialSpriteLayers.cs` con metadatos Unity.
- Coordinación en `LuffyAnimation.cs`, adopción de las funciones de renderizado compartidas en `LuffyPistolPresentation.cs` y superposición de diagnóstico en `GatlingPreview.cs`.
- Referencias de Gatling añadidas a `GatlingCombatPreview.unity` y `BazookaCombatPreview.unity`.
- Cobertura en `LuffyGatlingAssetTests.cs` y `LuffyGatlingTests.cs`.

## Pruebas y evidencias

Las pruebas se ejecutaron sobre una copia temporal con Unity 6000.6.7f1 en la sesión de Windows `jorge`. Los prototipos de 002B son compuestos PNG. La evidencia de 002C procede de la cámara de Unity durante PlayMode con D3D11. La sonda se añadió y retiró en la copia temporal.

| Captura nueva | Evidencia |
| --- | --- |
| Derecha, 19 exposiciones y vuelta a locomoción | [Lámina](../Logs/LUFFY-SPECIAL-002C/evidencia/19-exposiciones-Derecha.png) · [GIF](../Logs/LUFFY-SPECIAL-002C/evidencia/Gatling-Derecha.gif) · [CSV](../Logs/LUFFY-SPECIAL-002C/runtime-revision/Derecha/frames.csv) |
| Relevo del golpe 2 | [Detalle en tres fotogramas](../Logs/LUFFY-SPECIAL-002C/evidencia/Relevo-Derecha-detalle.png) |
| Izquierda contra Alvida y vuelta a CombatIdle | [Lámina](../Logs/LUFFY-SPECIAL-002C/evidencia/19-exposiciones-Izquierda-Alvida.png) · [GIF](../Logs/LUFFY-SPECIAL-002C/evidencia/Gatling-Izquierda-Alvida.gif) · [CSV](../Logs/LUFFY-SPECIAL-002C/runtime-revision/Izquierda-Alvida/frames.csv) |
| Desactivación durante el primer relevo | [GIF](../Logs/LUFFY-SPECIAL-002C/evidencia/Gatling-Cancelacion.gif) · [Cuerpo restaurado](../Logs/LUFFY-SPECIAL-002C/evidencia/Cancelacion-limpia.png) · [CSV](../Logs/LUFFY-SPECIAL-002C/runtime-revision/Cancelacion/frames.csv) |

Las secuencias completas muestran 01–19 y después 00. La cancelación pasa de 04, con ambos pares visibles, a 00, con ambos ocultos. La corrida con cámara aprobó [3/3](../Logs/LUFFY-SPECIAL-002C/Captura-revision.xml). La prueba izquierda comprobó **ocho reducciones de 5 HP en Alvida, 40 HP en total desde el comienzo de Gatling**, y las ocho aperturas con paso de física de 0,02 s. El reloj del CSV mide desde la primera entrada a Preparation y sus muestras pueden estar entre pasos de física.

Las suites completas aprobaron [155/155 en EditMode](../Logs/LUFFY-SPECIAL-002C/EditMode.xml) y [159/159 en PlayMode](../Logs/LUFFY-SPECIAL-002C/PlayMode.xml). PlayMode incluyó Pistol, Bazooka y las comprobaciones de Gatling para reinicio de encuentro, recarga de escena, derrota, desactivación, orden de capas y retorno a `CombatIdle`. La primera corrida filtrada de PlayMode detectó una aserción situada antes del muestreo del impacto. Se corrigió la prueba para distinguir la entrada en la fase, la apertura de la hitbox durante ese mismo tick y la pérdida de 5 HP observada al terminar cada ventana. La corrida con cámara y la suite completa pasaron con esa corrección.

En el relevo a la derecha, el blanco de práctica puede tapar brevemente la punta del brazo saliente. Al ampliar la imagen se aprecia también el puño de contrapeso incorporado al cuerpo detrás del torso mientras se atenúa la extremidad saliente. La lectura de los dos pares en movimiento se conserva a escala de juego. Una pose específica sin ese puño incorporado permitiría pulir el relevo en una revisión artística posterior.

## Git

Rama `feature/alvida-boss`, base `cfdebe0ec084b8fc7c1f069692b94f3efb0c6532`. Los cambios quedan locales y sin preparar, con los archivos de 002A y 002B y el stash `94cc8cd` de Coby conservados. Los archivos de combate, prefabs y ajustes de física siguen coincidiendo con el respaldo.
