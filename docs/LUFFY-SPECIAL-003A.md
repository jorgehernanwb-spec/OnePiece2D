# LUFFY-SPECIAL-003A — Diseño técnico y artístico de Gomu Gomu no Bazooka

## Implementación actual

`LuffyBazooka` controla el ataque en `BazookaCombatPreview`. El objeto Luffy de la escena también contiene Pistol, Gatling y sus presentaciones. Pistol se usa además en `PistolCombatPreview` y `GatlingCombatPreview`. Gatling se usa en las dos escenas de especiales posteriores a Pistol. El controlador `Luffy_Idle_01.controller` aporta `CombatIdle`, locomoción y poses normales. Las referencias de los tres especiales están en escenas y no se encontraron instancias de sus componentes en prefabs. `BazookaPreview` muestra fase, progreso, dos brazos esquemáticos a ±0,11 unidades del eje y el área de combate durante Extension e Impact. [Combate](../Assets/_Game/Scripts/Combat/LuffyBazooka.cs) · [Vista esquemática](../Assets/_Game/Scripts/Player/BazookaPreview.cs) · [Escena](../Assets/_Game/Scenes/BazookaCombatPreview.unity)

| Parámetro | Comprobación |
| --- | --- |
| Entrada | **U** encola la petición. El siguiente paso de física valida perfil, suelo, motor activo, ausencia de agachado o petición de agachado, guardia solicitada, permiso de combate, disponibilidad del especial y propiedad exclusiva. |
| Entrega | **65 HP**, `HitDelivery.Bazooka`, reacción `Knockback` de 0,28 s y empuje configurado de 0,24. Se deduplica por receptor durante toda la ventana. |
| Área | Rectángulo frontal desde **0,45** hasta **3,00 unidades** desde el hombro lógico. Altura 0,82 y eje a +0,16 respecto al Rigidbody. El rectángulo crece con la extensión. |
| Recursos de combate | **50 PE**, **6 s** de enfriamiento y progresión Pistol → Gatling → Bazooka en el primer uso. La financiación de remate existente puede cubrir el faltante cuando corresponde. |
| Orientación y movimiento | El sentido del motor se fija al aceptar U. La posesión de la acción bloquea desplazamiento horizontal por entrada, salto, agachado y ataques normales. |
| Cancelación | Fin normal de Recovery, pérdida de propiedad, motor inactivo, pérdida de suelo o permiso, derrota, respawn y desactivación. Un cambio de escena desactiva o destruye el objeto. La presentación debe limpiar por esas salidas y dejar que el Animator escoja la locomoción válida. |

[Propiedad del especial](../Assets/_Game/Scripts/Combat/LuffyCombat.cs) · [Consumo y disponibilidad](../Assets/_Game/Scripts/Combat/SpecialPowerState.cs)

## Reloj y ventana real

La acción empieza al aceptarse en física. El perfil define **0,50 s de Preparation**, **0,15 s activos** que incluyen los **0,08 s de Extension**, **0,20 s de Retraction** y **0,30 s de Recovery**. El total nominal es **1,15 s**. Con el paso actual de 0,02 s y un lanzamiento sin interrupción, la ventana termina en el primer tick posterior al límite nominal de 0,65 s. Retraction entra a **0,66 s**, Recovery a **0,86 s** e Idle a **1,16 s**. Esos tiempos del paso físico se deducen del código y la configuración, sin una medición nueva de PlayMode.

Al entrar en Extension, `BeginAttack` limpia la deduplicación una vez. El alcance firmado pasa de −0,20 a 3,00 mediante `FistReach`. En el tick 0,50 s el ancho de `ImpactArea` es cero. En **0,52 / 0,54 / 0,56 s** el extremo llega a aproximadamente **0,60 / 1,40 / 2,20 unidades**. Ya puede haber contacto en esos ticks. La fase `Impact` comienza a **0,58 s**, y conserva el alcance máximo en **0,58 / 0,60 / 0,62 / 0,64 s**. Se mantiene la misma deduplicación al pasar de Extension a Impact. Cada receptor puede recibir un solo golpe válido, incluso con dos palmas visibles y varios colliders. [Muestreo y deduplicación](../Assets/_Game/Scripts/Combat/AttackHitbox.cs) · [Paso físico](../ProjectSettings/TimeManager.asset)

## Remate de Alvida

Alvida parte con **750 HP** en Phase1. Al bajar de la mitad entra en una transición de 0,60 s y vuelve a atacar en Phase2. El combate ajusta la recuperación de los ataques pesados en Phase2. Al llegar al suelo de **1 HP**, queda Vulnerable y se pausa el ataque del jefe. Los golpes normales, Pistol y Gatling entregan daño estándar y no cambian ese estado. Un Bazooka sin contacto tampoco cambia el estado. Un Bazooka que baja por primera vez de ese suelo deja a Alvida Vulnerable. Solo un contacto válido posterior con `HitDelivery.Bazooka`, cuando ya está Vulnerable, pone la salud a cero y entra en Defeated. Un mismo lanzamiento no puede abrir Vulnerable y luego rematar al mismo receptor por la deduplicación de la hitbox.

`AlvidaBoss.Defeated` se emite al entrar en derrota y el jefe deja de aceptar daño. `AlvidaAttackPresentation` entrega esa señal al Animator. El clip `Alvida_Defeat` se reproduce sin bucle, tiene su última clave `Defeat_08` en 1,50 s y la deja visible mientras el estado Defeat permanezca activo. Las pruebas existentes verifican el evento único, el fotograma sostenido y la salida al reiniciar el encuentro. El futuro renderer de Bazooka depende del reloj de Luffy y deja esta decisión al receptor de daño. [Jefe](../Assets/_Game/Scripts/Enemies/AlvidaBoss.cs) · [Presentación de Alvida](../Assets/_Game/Scripts/Enemies/AlvidaAttackPresentation.cs) · [Pruebas del remate](../Assets/_Game/Tests/PlayMode/LuffyBazookaTests.cs) · [Pruebas de fases y ataques](../Assets/_Game/Tests/PlayMode/AlvidaBossTests.cs)

## Referencias y arte propuesto

| Familia | Importación comprobada | Aplicación |
| --- | --- | --- |
| CombatIdle, CombatWalk, PunchA y PunchB | 4, 8, 4 y 4 PNG de 320 × 384, 192 PPU, pivote (160,30), filtro Bilinear. | Mantener el apoyo y las proporciones, recuperar la guardia y estudiar la torsión de hombros. |
| Pistol | 9 cuerpos con las medidas anteriores y filtro Point. 6 brazos de 672 × 64, pivote (12,32) y 6 puños de 64 × 64, pivote (32,32). Todo a 192 PPU y Point. | Usar la guarda y recuperación como referencias. El brazo largo sirve como referencia para una extensión de escala similar y el solape en la muñeca. |
| Gatling | 4 cuerpos a las medidas indicadas, 6 brazos por lado de 400 × 80, pivote (12,40), y 2 puños de 64 × 64, pivote (32,32). Todo a 192 PPU y Point. | Referencia de dos pares separados, orden de capas y colocación de hombros. Las poses con puño incorporado se reservan para los momentos en que las manos separadas están ocultas. |

Para 003B se recomiendan **4 poses de cuerpo** reutilizadas en la secuencia: guardia, carga con el torso recogido, empuje de dos hombros y recuperación. Guardia y recuperación pueden partir de un cuerpo de referencia; carga y empuje requieren dibujo de ambos hombros con las manos separadas. Conservar 320 × 384, 192 PPU, pivote (160,30), sombrero a la espalda y la línea de apoyo de CombatIdle. El tronco hace una torsión corta y los pies se mantienen apoyados. Solo se deforma el largo de los brazos.

Preparar **4 variantes por brazo** (plegado hacia atrás, alcance medio, largo y retracción) y **2 palmas abiertas por mano** (preparación en tres cuartos y empuje hacia el objetivo). La palma debe distinguir el pulgar y la base de los dedos. El brazo posterior se muestra algo más alto y el antebrazo anterior conserva separación para que ambos perfiles se lean al máximo alcance. Reservar un pequeño solape en muñeca y hombro, y definir los pivotes de las palmas en la muñeca para conservar el volumen y la unión al animar. Como punto de partida, probar brazos de 672 × 80, palmas de 80 × 80 y Point, alfa, sin compresión ni mipmaps. Las medidas de extremidades y anclajes deben validarse con el dibujo a **576 px de alcance** a 192 PPU. Los puños cerrados de Pistol y Gatling sirven como referencia de escala.

## Exposiciones propuestas

Se recomiendan **11 exposiciones temporales**, más la vuelta a CombatIdle. La tabla usa los ticks actuales para las fronteras del combate. Los puntos internos de Preparation y Recovery son marcas de pose. La distancia X visual se lee del alcance firmado de `Fist - Shoulder`, con signo de la orientación fijada al aceptar. Ambas palmas comparten la punta en X. Como referencia de composición, separar sus centros a Y local +0,27 y +0,05 durante el empuje. La Y puede interpolar desde y hacia los anclajes dibujados al plegar, con los dos extremos alineados hacia el blanco a máxima extensión.

| Exposición | Tiempo en s | Fase y pose | Brazos y palmas |
| ---: | --- | --- | --- |
| 01 | 0,00–0,24 | Preparation, guardia abierta | Ambas manos cerca de X +0,45 al inicio y empiezan a retroceder. |
| 02 | 0,24–0,42 | Preparation, recoge | Dos codos retroceden, palmas abiertas en tres cuartos. |
| 03 | 0,42–0,50 | Preparation, carga firme | Palmas por detrás del eje, hasta X −0,20 en la transición. |
| 04 | 0,50–0,52 | Extension, salida | Ambos brazos plegados comienzan a avanzar desde X −0,20. Ancho de área cero en el primer tick. |
| 05 | 0,52–0,54 | Extension, avance corto | Palmas por delante, X +0,60 al inicio. Primer contacto posible. |
| 06 | 0,54–0,58 | Extension, empuje | X +1,40 al inicio y +2,20 al siguiente tick. La apertura de ambas palmas se lee antes de alcanzar el máximo. |
| 07 | 0,58–0,66 | Impact, máxima extensión | Palmas a X +3,00, alturas separadas, dedos abiertos hacia el blanco. |
| 08 | 0,66–0,76 | Retraction, libera | Los dos brazos parten del máximo y se acortan sin área de impacto. |
| 09 | 0,76–0,86 | Retraction, recoge | X +1,725 a mitad de retracción y +0,45 al entrar en Recovery. |
| 10 | 0,86–1,00 | Recovery, asienta | Codos se recogen, los pares separados se ocultan al entrar en pose de guarda. |
| 11 | 1,00–1,16 | Recovery, guarda | Recuperación con manos incorporadas. El Animator toma el relevo cuando llega Idle. |

El impacto se puede enfatizar con unas líneas cortas de fuerza junto a las palmas al alcanzar máxima extensión, con baja opacidad y una salida breve. El prototipo lo muestra como acento de la pose 07. Una señal que pretenda comunicar contacto confirmado deberá esperar evidencia del combate, especialmente porque un golpe cercano puede ocurrir en Extension. El acento mantiene visibles las palmas y la silueta de Alvida, y se limita a renderizado sin collider ni evento de daño.

## Arquitectura recomendada e integración posterior

1. Reutilizar `SpecialSpriteLayers` para instanciar y colocar renderers, heredar materiales y orden base, y asignar sprites y Flip X. Coordinar el renderer corporal y las presentaciones auxiliares desde `LuffyAnimation` con la exclusión entre Pistol, Gatling y Bazooka. Bazooka necesita selección propia de poses y un cálculo de extremos simultáneos. Los perfiles y lectores de Pistol y Gatling siguen siendo independientes. [Funciones compartidas](../Assets/_Game/Scripts/Player/SpecialSpriteLayers.cs) · [Pistol](LUFFY-SPECIAL-001C.md) · [Gatling](LUFFY-SPECIAL-002C.md)
2. Mantener cuerpo, brazo y palma de cada lado como cinco renderers. Dibujar el par posterior en −2/−1, cuerpo en 0 y el par anterior en +1/+2 respecto de `Visual`. Esto deja que el torso tape la raíz del brazo posterior. Reflejar cada sprite con Flip X y multiplicar una vez por el sentido las posiciones X; reflejar también el signo de la rotación aplicada. Mantener la identidad de cada mano y su Y en ambas direcciones. Verificar los dos hombros y ambas muñecas cuando el alcance firmado cruza cero. Usar un dibujo plegado para ese tramo y evitar que invertir una escala arrastre la palma al lado incorrecto.
3. Escuchar `PhaseChanged`, consultar `PhaseProgress` y samplear `Fist` en la presentación de cada frame. La entrada en Preparation ocurre tras aceptar U. Conservar Recovery completo en vez de restaurar el renderer al cerrar la hitbox. Al llegar a Idle, desactivar, reiniciar o descargar escena, limpiar ambas extremidades, palmas y efecto temporal, y devolver el renderer normal. Reutilizar el Animator de locomoción para volver a CombatIdle o al estado compatible con la cancelación.
4. Antes de integrar revisar siluetas, orientación de palmas y solapes a escala de juego en ambos sentidos. En la integración comprobar ataque rechazado, exclusión entre especiales, cancelación durante Extension, hitboxes únicas y siete ticks útiles, golpes con varios colliders y el remate real. Probar un fallo cuando Alvida está Vulnerable, un lanzamiento que abre Vulnerable y el contacto posterior que conserva `Defeat_08`. El control de capas o del efecto visual no interviene en el daño ni en la derrota.

## Prototipo, pruebas y Git

[Lámina con ambas orientaciones](../Logs/LUFFY-SPECIAL-003A/Bazooka-lamina.png) · [GIF esquemático](../Logs/LUFFY-SPECIAL-003A/Bazooka-esquematico.gif)

Los diagramas muestran las once exposiciones y la salida con ambos sentidos. Cian y coral identifican las extremidades posterior y anterior. El GIF y la lámina se construyeron fuera de Unity como estudios de silueta y tiempo. No se crearon sprites de producción. Se auditó el código, escenas, metadatos y resultados archivados. **155/155 EditMode y 159/159 PlayMode** corresponden a 002C en Unity 6000.6.7f1. Esta etapa no ejecutó suites nuevas.

Rama `feature/alvida-boss` sobre `c15eeda63b6c2fd677a2a227a12ee00036de8422`. El informe es el único cambio visible a Git y los prototipos quedan en `Logs/`. El stash de Coby `94cc8cd` sigue intacto. 003B queda pendiente.
