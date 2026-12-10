# LUFFY-SPECIAL-003C — Integración de Gomu Gomu no Bazooka

## Presentación

`LuffyBazookaPresentation` referencia los 16 sprites de 003B en `BazookaCombatPreview`. Crea cinco hijos de Luffy mediante `SpecialSpriteLayers`: cuerpo y dos pares independientes brazo–palma. El par izquierdo se dibuja detrás del cuerpo con órdenes relativos −2/−1; el derecho delante con +1/+2. Todos heredan la Sorting Layer y el material de `Visual`. `LuffyAnimation` arbitra el renderer normal entre Pistol, Gatling y Bazooka. La presentación del especial toma el control al entrar en Preparation y devuelve el renderer habitual al terminar. El panel de `BazookaPreview` conserva fase y progreso, y oculta el brazo esquemático cuando se muestra el arte. No se añadieron estados, clips ni eventos de daño al Animator. [Presentación](../Assets/_Game/Scripts/Player/LuffyBazookaPresentation.cs) · [Funciones compartidas](../Assets/_Game/Scripts/Player/SpecialSpriteLayers.cs)

Los cuerpos conservan 320 × 384, pivote (160,30), 192 PPU, filtro Point, escala y apoyo. Los brazos usan sus pivotes de hombro, incluido el margen adicional de la variante izquierda Folded. Las palmas usan su pivote de muñeca (22,40) y mantienen su escala. Se ajusta la rotación y longitud para hacer coincidir el extremo dibujado de cada brazo con la muñeca. Cerca del cuerpo, el grosor puede reducirse cuando la distancia entre hombro y muñeca es menor que el desnivel del dibujo. El centro de contacto está 17 px por delante de cada muñeca a máxima apertura, a **3,00 unidades** del pivote horizontal. La separación vertical en esa pose es 41 px. Flip X refleja cada sprite, su posición local X y el signo del giro del brazo. La diferencia de alturas y el orden de los pares se conservan. [Coordenadas y pivotes](LUFFY-SPECIAL-003B.md)

## Exposiciones y combate

Los cambios de fase se reciben por `PhaseChanged`. Dentro de la fase la presentación usa `PhaseProgress` y la distancia firmada entre `Fist` y `Shoulder`. Refresca en `LateUpdate` para mover las dos muñecas desde el mismo reloj. Durante la carga, el posterior se separa hacia atrás y puede quedar parcialmente tapado por el sombrero. El desplazamiento se lleva a cero antes del primer alcance útil. Cerca del hombro se elige Folded o Start según si la muñeca está detrás o delante, de forma independiente por lado. Recovery recoge ambos pares y pasa a `Recover`, con las manos incorporadas al cuerpo.

| Exposición | Inicio desde aceptación | Fase | Cuerpo | Brazos y palmas |
| ---: | ---: | --- | --- | --- |
| 01 | 0,00 s | Preparation | Prepare | Dos pares visibles, palmas Load en guardia |
| 02 | 0,24 s | Preparation | Charge | Recogida de ambos codos, Load |
| 03 | 0,42 s | Preparation | Charge | Tensión, Folded y Load |
| 04 | 0,50 s | Extension | Charge | Salida desde la carga, Load |
| 05 | 0,52 s | Extension | Thrust | Start y Push, centro de palma a 0,60 unidades |
| 06 | 0,54 s | Extension | Thrust | Start hacia Long, Push, avance de 1,40 a 2,20 en los ticks intermedios |
| 07 | 0,58 s | Impact | Thrust | Ambos Long y Push a máxima apertura |
| 08 | 0,66 s | Retraction | Thrust | Ambos Long acortándose, Push |
| 09 | 0,76 s | Retraction | Thrust | Ambos Retract y Push |
| 10 | 0,86 s | Recovery | Prepare | Dos pares recogidos, palmas Load |
| 11 | 1,00 s | Recovery | Recover | Cuerpo de guarda, brazos y palmas separados ocultos |
| — | 1,16 s | Idle | Renderer normal | Capas del especial desactivadas |

`LuffyBazooka` mantiene U, **65 HP**, **3,00 unidades**, **50 PE** y **6 s** de enfriamiento. Preparation dura 0,50 s, Extension 0,08 s, la ventana activa total dura 0,15 s e incluye Extension, Retraction dura 0,20 s y Recovery 0,30 s. El total nominal es 1,15 s y la salida por ticks con paso de 0,02 s se observa a 1,16 s. En 0,50 s el área tiene ancho cero. El primer muestreo útil puede conectar a **0,52 s**, antes de la máxima apertura de **0,58 s**. Una única instancia de `AttackHitbox` deduplica cada receptor durante Extension e Impact. Las manos y los brazos carecen de colliders. [Auditoría de tiempos](LUFFY-SPECIAL-003A.md) · [Combate existente](../Assets/_Game/Scripts/Combat/LuffyBazooka.cs)

Al recibir Idle, desactivar o destruir la presentación, se limpian ambos pares. Las rutas de muerte, respawn, reinicio y pérdida de control siguen a cargo del combate. Al terminar en suelo y reposo, la locomoción existente lleva a `CombatIdle`. El receptor de daño de Alvida continúa siendo la única autoridad para Vulnerable y Defeated.

## Archivos

- `LuffyBazookaPresentation.cs` y su metadato.
- `LuffyAnimation.cs`, `BazookaPreview.cs` y la referencia serializada en `BazookaCombatPreview.unity`.
- `LuffyBazookaAssetTests.cs` y `LuffyBazookaTests.cs`.
- Los 16 PNG y metadatos de 003B quedan en su ubicación original. Los informes de 003A y 003B se conservan.

## Pruebas y evidencias

Las pruebas se ejecutan con Unity 6000.6.7f1 bajo Windows `jorge` en una copia temporal. Las capturas de esta etapa proceden de la cámara de Unity en PlayMode. La sonda de grabación se usa únicamente en la copia. Los compuestos PNG de 003B son referencias de arte.

Las suites completas aprobaron [155/155 EditMode](../Logs/LUFFY-SPECIAL-003C/EditMode.xml) y [161/161 PlayMode](../Logs/LUFFY-SPECIAL-003C/PlayMode.xml). PlayMode incluyó las regresiones de Pistol y Gatling, el rechazo por energía insuficiente y por enfriamiento con energía disponible, y la limpieza por respawn, desactivación y recarga de escena.

| Caso | Resultado | Evidencia de PlayMode |
| --- | --- | --- |
| Derecha, blanco de prueba | Once exposiciones y vuelta a reposo. El blanco cercano recibe 65 HP a 0,52 s y conserva un solo impacto hasta el final. El blanco normal registra igualmente un solo impacto de Bazooka. | [Lámina](../Logs/LUFFY-SPECIAL-003C/evidencia/11-exposiciones-Derecha.png) · [GIF](../Logs/LUFFY-SPECIAL-003C/evidencia/Bazooka-Derecha.gif) |
| Izquierda, Alvida sana | 750 → 685 HP; sigue en Phase1, sin Defeated. Once exposiciones y vuelta a CombatIdle. | [Lámina](../Logs/LUFFY-SPECIAL-003C/evidencia/11-exposiciones-Izquierda-Alvida.png) · [GIF](../Logs/LUFFY-SPECIAL-003C/evidencia/Bazooka-Izquierda-Alvida.gif) · [CSV](../Logs/LUFFY-SPECIAL-003C/runtime-camara/Izquierda-Alvida/frames.csv) |
| Bazooka abre Vulnerable | 50 → 1 HP; se mantiene Vulnerable durante toda la ventana y la recuperación. | [GIF](../Logs/LUFFY-SPECIAL-003C/evidencia/Bazooka-Remate-1.gif) · [CSV](../Logs/LUFFY-SPECIAL-003C/runtime-camara/Remate-1/frames.csv) |
| Bazooka remata a Alvida Vulnerable | 1 → 0 HP; un evento Defeated y un clip de derrota. `Defeat_08` permanece hasta reiniciar el encuentro. | [GIF](../Logs/LUFFY-SPECIAL-003C/evidencia/Bazooka-Remate-2.gif) · [Defeat_08](../Logs/LUFFY-SPECIAL-003C/evidencia/Alvida-Defeat_08.png) · [CSV](../Logs/LUFFY-SPECIAL-003C/runtime-camara/Remate-2/frames.csv) |
| Bazooka fallido | Se ejecutan las once exposiciones; Alvida sigue Vulnerable a 1 HP. | [GIF](../Logs/LUFFY-SPECIAL-003C/evidencia/Bazooka-Fallo.gif) · [CSV](../Logs/LUFFY-SPECIAL-003C/runtime-camara/Fallo/frames.csv) |
| Cancelación por respawn | Se interrumpe Extension y la exposición vuelve a cero, con las cuatro capas de extremidades ocultas y el cuerpo normal visible. Alvida sigue a 750 HP. | [GIF](../Logs/LUFFY-SPECIAL-003C/evidencia/Bazooka-Cancelacion.gif) · [Pantalla restaurada](../Logs/LUFFY-SPECIAL-003C/evidencia/Cancelacion-limpia.png) · [CSV](../Logs/LUFFY-SPECIAL-003C/runtime-camara/Cancelacion/frames.csv) |

La corrida con cámara aprobó [5/5](../Logs/LUFFY-SPECIAL-003C/Captura-camara.xml). En ambas direcciones, la primera imagen de cada exposición se grabó aproximadamente 0,01 s después del tick correspondiente y no reemplaza los tiempos físicos de la tabla. La prueba de contacto comprueba el tick de 0,52 s directamente. El primer intento de grabación falló porque la cámara de la escena no está etiquetada como cámara principal. La sonda revisada selecciona la cámara de la escena y las capturas anteriores corresponden a esa ejecución.

En la revisión de imagen, ambos hombros conservan la unión y las dos palmas se distinguen a máxima extensión. Frente a Alvida a corta distancia, parte del brazo posterior queda detrás de su silueta. Las palmas de Luffy siguen visibles en el extremo durante la apertura. El blanco cercano de la prueba de 0,52 s tapa parte del brazo durante el avance a la derecha. Es un objeto de esa prueba; se conserva el orden visual del escenario. La ocultación parcial de la mano posterior por el sombrero durante la carga es la de 003B. [Detalle a escala ampliada](../Logs/LUFFY-SPECIAL-003C/evidencia/Detalle-palmas-y-Defeat_08.png)

## Git

`feature/alvida-boss`, base `c15eeda63b6c2fd677a2a227a12ee00036de8422`. Los cambios quedan locales y sin preparar, junto con 003A y 003B. Los 45 archivos de Unity nuevos o modificados coinciden byte por byte con la copia de pruebas. Los archivos de combate, prefabs, ajustes de física y animaciones de Alvida coinciden con el respaldo. El stash de Coby `94cc8cd` se conserva.
