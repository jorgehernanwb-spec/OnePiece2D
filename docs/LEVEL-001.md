# LEVEL-001 — Auditoría integral del nivel del barco de Alvida

## Resultado

El proyecto dispone de un tramo de movimiento y combate para probar en cubierta, seis escenas de validación independientes y dos escenas auxiliares de Unity. **La configuración actual no ofrece un recorrido continuo hasta Alvida.** La única escena habilitada en el build es `PrototypeMovement`. La única llamada de producción a carga de escena recarga la escena del propio jugador al reiniciar después de Game Over. El grupo de espadachines registra su derrota y suelta una ficha, pero esa condición no dispara una salida. La escena que contiene el remate auténtico con Bazooka funciona como banco de pruebas separado. [Configuración de build](../ProjectSettings/EditorBuildSettings.asset) · [Reinicio](../Assets/_Game/Scripts/Core/PrototypeRun.cs) · [Oleada de cubierta](../Assets/_Game/Scripts/Enemies/PrototypeEncounterProgress.cs)

Se auditó el respaldo GIT-020, `883659590bc727a2be6551f2e1b35d0d654ddf2a`, en `feature/alvida-boss`. El árbol estaba limpio al comenzar. Al retomar la auditoría se conservaron el borrador y los resultados de las dos suites. Se inspeccionaron código, escenas, prefabs, importadores, pruebas y los informes de Luffy, Coby y Alvida. El informe es el único cambio de repositorio. El stash de Coby `94cc8cd` permanece intacto.

### Por qué el build tiene una sola entrada

`EditorBuildSettings.asset` conserva la lista introducida en `c2bd369`: `PrototypeMovement` habilitada y `SampleScene` deshabilitada. Las escenas posteriores se añadieron como bancos de prueba; los tests de Alvida y los especiales las abren por ruta con `EditorSceneManager.LoadSceneAsyncInPlayMode` y varios comprueban expresamente que estén fuera de la lista del build. Esto explica por qué pasan las pruebas del jefe aunque el jugador que arranca el build no tenga acceso a su arena. Habilitar las vistas por sí solo no resolvería el avance, la persistencia de la partida ni el cierre. [Prueba de escena de entrada](../Assets/_Game/Tests/PlayMode/PrototypeMovementSceneTests.cs) · [Prueba de aislamiento de Bazooka](../Assets/_Game/Tests/EditMode/LuffyBazookaAssetTests.cs)

## Inventario de escenas

En la tabla, las rutas de las siete escenas propias son relativas a `Assets/_Game/Scenes/`. Las coordenadas son XY de la raíz de Luffy o de la figura de referencia. La utilidad de las vistas previas es la indicada por sus componentes y pruebas; ninguna vista previa conecta automáticamente con otra escena. No se encontraron diálogos en ninguna escena.

| Escena y estado | Escenario, entrada y actores | Objetivos, eventos y salida |
| --- | --- | --- |
| `PrototypeMovement.unity` · prototipo jugable habilitado | Geometría de cubierta, huecos y plataformas. Luffy en (−1,62; 0,48). Coby, tres espadachines de cubierta central, corpulento, pistolero, objetivo de entrenamiento y tirador de defensa. | Movimiento libre, combate, salto y guardia. La oleada de espadachines marca completados su zona y su ID y suelta una ficha. Vida agotada activa la secuencia de derrota, reaparición o Game Over. R recarga esta escena. Falta una salida de nivel, una condición global de victoria y la conexión con Alvida. |
| `AlvidaIdlePreview.unity` · vista de arte | Encuadre de reposo con piso de referencia. La figura de Luffy es una referencia de escala en (−0,90; −0,14). Alvida mediante prefab de vista Idle. | Comprobar escala y reposo. Carece de personaje controlable, objetivos, combate y finalización. Unity registra un evento sin función en el clip `Alvida_Idle` de esta vista. |
| `AlvidaMovementPreview.unity` · prueba de motor | Cubiertas y hueco de prueba. La figura `Luffy - movement target` en (1,50; −0,14) es un blanco de movimiento. Alvida usa el prefab de locomoción. | Verificar detección, aproximación, parada y protección de bordes. Carece de recorrido controlable y finalización. |
| `AlvidaCombatPreview.unity` · prueba del jefe | Arena de referencia. Luffy en (1,50; 0,91). Alvida con combate y jefe, comandos de prueba y estado de especiales para financiación. | Probar ataques, fases, daño, vulnerabilidad y reset de encuentro. Puede dejar al jefe Vulnerable, pero la escena carece del lanzador de Bazooka. No es la ruta de victoria jugable. |
| `PistolCombatPreview.unity` · prueba del primer especial | Arena corta y cámara ortográfica fija. Luffy en (0; 0,91), Alvida, Coby observador y blanco de entrenamiento en X 2,55. | Lanzar Pistol, probar alcance, orientación, coste y avance del registro de primer uso. Gatling no está conectado. Sin objetivos de campaña ni salida. |
| `GatlingCombatPreview.unity` · prueba de dos especiales | Arena corta y cámara fija. Luffy en (0; 0,91), Alvida, Coby y blanco en X 1,55. | Pistol desbloquea Gatling. Se verifican los ocho golpes y la limpieza de capas. Bazooka no está conectado en esta escena. Sin salida. |
| `BazookaCombatPreview.unity` · prueba integral de especiales y remate | Arena corta y cámara fija. Luffy en (0; 0,91), Alvida, Coby y blanco en X 1,55. | Pistol → Gatling → Bazooka, daño a Alvida, Vulnerable, remate válido y pose final. El panel permite reiniciar el encuentro. Defeated no activa un cierre narrativo ni cambia de escena. |
| `Assets/Scenes/SampleScene.unity` · auxiliar | Cámara y luz 2D. Consta deshabilitada en la configuración de build. | Escena de ejemplo, sin actores ni objetivos del nivel. |
| `Assets/Settings/Scenes/URP2DSceneTemplate.unity` · auxiliar | Cámara y luz 2D. Plantilla fuera del build. | Base de renderizado, sin recorrido. |

## Progresión, guardado y reaparición

- **Tutorial y recorrido.** `PrototypeMovement` expone bancos de prueba y entradas de depuración, pero no hay un tutorial por objetivos. El jugador puede volver horizontalmente hasta el límite: X −9,5 a 35,5. La cámara de seguimiento responde a cruces y desniveles, con zona muerta y límites de mundo. El primer bloqueo de progresión es estructural: el cumplimiento local del encuentro no se conecta a un controlador que abra el siguiente tramo.
- **Caídas y vidas.** `PrototypeMovementBounds` recuerda el último apoyo, pero `RespawnAtStart` usa el punto inicial y no el último apoyo. Si Y cae por debajo de −6 en el prototipo, recoloca al jugador, pone a cero la velocidad y notifica a cámara y presentación. La caída por hueco no equivale a perder una vida por derrota de combate. `LuffyDefeat` implementa tres vidas, cinemática de derrota, recuperación de vida y defensa, protección temporal y Game Over con R. Este componente está cableado en `PrototypeMovement`, no como flujo de nivel de los previews.
- **Persistencia.** `RunProgress` conserva estados de enemigos, zonas, oleadas, objetos y especiales mientras vive la instancia de `PrototypeRun`. Las primeras reapariciones dentro de escena conservan ese objeto. Recargar la escena con R crea una partida nueva. Las vistas de especiales prueban que fases, reset de encuentro y respawn local conservan su registro de energía, secuencia y cooldown. En la escena de entrada no está conectado `LuffySpecialPowers`; tampoco hay transferencia de vida, energía ni progreso entre escenas, checkpoint serializado ni guardado en disco. [Estado de partida](../Assets/_Game/Scripts/Core/RunProgress.cs) · [Límites y caídas](../Assets/_Game/Scripts/Player/PrototypeMovementBounds.cs) · [Pruebas de especiales](../Assets/_Game/Tests/PlayMode/SpecialPowersTests.cs)

## Luffy

| Componente | Implementado y comprobable | Integración pendiente |
| --- | --- | --- |
| Movimiento y cámara | Caminar, salto, agachado con ajuste de collider, caída, aterrizaje y retorno a locomoción. Un descenso de apoyo de al menos 1,20 activa la amortiguación. La cámara ortográfica sigue cruces y cambios de altura establecidos. | Definir geometría de cada tramo, límites, puntos de entrada y condiciones de avance; validar bordes con arte definitivo. |
| Ataques terrestres | J alterna puños, K ejecuta patada. `ComboSequence` resuelve las ocho secuencias de tres entradas J/K y su ventana de enlace. Hay puño y barrido agachados. | Enseñar las entradas y dar espacio para usarlas contra cada enemigo en la ruta real. |
| Patada aérea | K una vez por periodo en el aire. El cuarto cuadro separa torso, tramo extensible y pie. Consulta el sólido vertical más próximo y limita el alcance a 1,85; el punto de suela controla la caja de daño. | Revisar acabado del recorte y unión al pie a resolución final. |
| Guardia, resistencia y rebote | Shift en suelo, de pie y agachado; defensa frontal, rotura y recuperación. 100 de resistencia nominal, coste 20/25/30 para puño/sable/bala. El rebote cambia dueño y bando del proyectil. | No se encontró un contraataque preciso independiente basado en ventana de tiempo. El rebote existente depende de guardia frontal, dirección y resistencia. |
| Sombrero | Pasa a la espalda en ataque; a los 2,5 s desde el fin del último ataque puede comenzar `HatPutOn` en una pose compatible. Se puede aplazar por guardia, aire u otros estados, e interrumpir con ataque. | Revalidar en el encuadre final y en la transición entre tramos. |
| Especiales | Pistol, Gatling y Bazooka tienen lógica, energía, cooldown, ventanas de impacto y presentación por capas. El primer uso requiere respetar la secuencia comprobada. Tras completarla quedan disponibles libremente con energía y cooldown. | Montarlos en la ruta publicada sobre una instancia de progreso que dure el nivel entero y enseñar el orden sin consumir una posibilidad de remate. |

[Combate terrestre y pruebas](../Assets/_Game/Tests/EditMode/NormalCombatTests.cs) · [Guardia](../Assets/_Game/Scripts/Combat/LuffyDefense.cs) · [Sombrero](../Assets/_Game/Scripts/Player/LuffyHat.cs) · [Alcance aéreo](../Assets/_Game/Scripts/Combat/ElasticAirKick.cs)

## Enemigos y NPC

| Actor | Implementación actual | Pendiente de nivel |
| --- | --- | --- |
| Espadachín | Tres instancias con ID, 85 HP de prefab, detección, persecución, turnos compartidos, navegación de apoyos y salto. Corte de sable configurado a 18 HP; reacciones, derribo, derrota, permanencia en suelo y desvanecimiento. El encuentro usa la señal de derrota asentada. | Distribuir lecturas de ataque a escala de juego y decidir cómo se secuencian los tres frente al corpulento y al pistolero. La oleada existente solo cuenta a los espadachines. |
| Corpulento | 320 HP de prefab, movimiento y salto con comprobación de arcos, dos golpes de puño de 22,5 y 27 HP por defecto con ventanas y recuperación distintas, resistencia al primer impacto durante preparación, derribo y muerte. | Definir su papel en una oleada y validar que el recorrido final permite rutas alcanzables para un collider más ancho. |
| Pistolero | 100 HP de prefab. Adquisición, aviso, tiro de 12 HP, proyectil, recarga, retirada con navegación y golpe de culata al quedar acorralado. Proyectiles bloqueados por terreno y capaces de rebotar; derrota cancela disparo. | Ajustar la colocación a la cámara final y decidir su recompensa. Revisar transiciones de reacción, levantada y muerte con el arte final. |
| Coby | Prefab observador sin receptor de daño, seguimiento con separación, estados Observe/Scared y recuperación, búsqueda de rutas, salto, caída y aterrizaje. Distingue proyectiles que se acercan. Está en `PrototypeMovement` y los tres previews de especiales. | Conectar diálogo y eventos, definir cómo se reposiciona cuando cambia el tramo y probar cruces con la geometría final. Mantener su rol fuera de combate. |

[Pruebas de movimiento, enemigos y Coby](../Assets/_Game/Tests/PlayMode/LuffyMovementTests.cs) · [Observador](../Assets/_Game/Scripts/Npc/CobyObserver.cs)

## Historia, objetos y jefe

**Historia.** La carpeta de diálogo carece de contenido funcional. No hay globos, sistema equivalente, conversaciones con Coby, interacciones narrativas con piratas, presentación narrativa de Alvida, frases durante combate ni escena de cierre. La frase «¡Voy a ser el Rey de los Piratas!» tampoco se encontró en los recursos o código examinados. Los paneles de controles, barras y estados de prueba son interfaz de diagnóstico. Para cubrir las cinco interacciones, el plan reserva Coby al inicio, aviso antes del primer encuentro, amenaza del grupo pirata, presentación de Alvida y cierre con la frase de Luffy. Esto define puntos de flujo, aún sin guion ni activadores.

**Objetos.** Existe una ficha inicial y un drop de ficha al completar la oleada de espadas. `RunPickup` toca a un Luffy vivo, registra la recogida una sola vez y desaparece. No concede curación ni energía. Los estados de drop y recogida se conservan durante la misma partida y se reinician con R. No hay carne de curación gradual, joyas de energía, cajas o barriles rompibles, tirada aleatoria ni bombas de daño ambiental. El registro de ítems, `DamageReceiver` y los eventos de derrota son puntos de reutilización. [Ficha](../Assets/_Game/Scripts/Items/RunPickup.cs)

**Alvida.** Los previews implementan 750 HP, Phase1, transición bajo la mitad y Phase2 con recuperación pesada más corta. Sweep, Smash e Impact tienen ventanas y presentaciones propias. Hit respeta la prioridad de ataques y estados del encuentro. En 1 HP entra en Vulnerable y queda a la espera de un contacto válido de Bazooka. El golpe que abre Vulnerable deja el suelo de 1 HP; un fallo conserva ese estado. El remate válido emite Defeated una vez, reproduce el clip sin bucle y mantiene `Defeat_08` hasta reiniciar. 003C grabó 750→685, 50→1, fallo a 1 y 1→0 con la pose final. Su integración en la campaña sigue ausente, porque el build de entrada no tiene jefe ni Bazooka ni conduce a la arena de remate. [Código del jefe](../Assets/_Game/Scripts/Enemies/AlvidaBoss.cs) · [Pruebas del jefe](../Assets/_Game/Tests/PlayMode/AlvidaBossTests.cs) · [Pruebas y capturas de Bazooka](LUFFY-SPECIAL-003C.md)

## Revisión visual

| Prioridad | Hallazgo |
| --- | --- |
| Bloqueante | El escenario de build usa geometría de prototipo para cubiertas, huecos y plataformas. No se encontró un recorrido con arte final del barco, fondos narrativos, señalización de salida ni un encuadre de presentación y cierre del jefe. |
| Alta | Vida, defensa, vidas y ayudas F6–F8 aparecen en el HUD del prototipo. Energía y paneles de especiales viven en las vistas de prueba. Falta un HUD único de nivel que comunique desbloqueo, disponibilidad y objetivo. |
| Media | Solo existe la Sorting Layer Default. El suelo suele usar orden −1 y los personajes orden 0, con offsets de presentación en los especiales. Si se introducen decorados delanteros o fondos por profundidad, hay que verificar oclusión, legibilidad y escala en cada encuadre. Las vistas de prueba de combate tienen tamaño ortográfico 3,65; el prototipo usa seguimiento y tamaño 5. |
| Media | Luffy conserva sus sprites a 192 PPU, con familia de combate base Bilinear y especiales Point. Los enemigos tienen escalas propias de importación y necesitan una comparación conjunta contra el barco final. Los informes de producción señalan poses reutilizadas y acabado pendiente de algunas transiciones de enemigos. |
| Menor | Gatling conserva el puño de contrapeso del cuerpo durante parte del relevo y el blanco de prueba puede cubrir momentáneamente la punta saliente. Bazooka cruza detrás de parte del cuerpo de Alvida a corta distancia, con las dos palmas legibles a máxima apertura. |
| Menor | El salto de combate aún usa `CombatWalk_02` y la caída `CombatWalk_06`, poses provisionales con sombrero a la espalda. La antigua reducción de silueta por usar dibujos pequeños de AirKick para saltar ya no es la ruta actual. La patada aérea ya usa pie extensible y torso a escala 1; queda pulir contorno y costura del pie al máximo alcance. |

[Revisión previa del salto y patada aérea](LUFFY-004A.2.md) · [Observaciones de Gatling](LUFFY-SPECIAL-002C.md) · [Observaciones de Bazooka](LUFFY-SPECIAL-003C.md)

## Matriz de estado y orden de integración

| Componente | Estado | Siguiente entrega verificable |
| --- | --- | --- |
| Siete tramos del nivel | Pendiente | Definir mapa y contratos de entrada y salida. Las siete escenas actuales no constituyen siete tramos conectados. |
| Tutorial de controles | Parcial | Reusar movimiento, combate y guardia; añadir objetivos y señal de salida. |
| Exploración y plataformas | Parcial | Convertir la geometría de prototipo en un recorrido con arte y límites comprobados. |
| Combate, defensa y sombrero de Luffy | Implementado en prototipo | Validar con las distancias y alturas del recorrido. |
| Pistol, Gatling y Bazooka | Implementados en previews | Configurar el jugador del nivel y compartir progreso de partida. |
| Tres tipos de pirata | Implementados en prototipo | Distribuirlos por tramo y ajustar turnos, accesos y recompensas. |
| Coby | Implementado localmente | Conectar diálogo y reposición, probar geometría real. |
| Oleada y progreso local | Parcial | Añadir condiciones de entrada, contador completo, salida y validación de IDs. |
| Checkpoints y progreso entre tramos | Pendiente | Definir qué se conserva al reaparecer, avanzar y reiniciar; probar desde build. |
| Recompensas y objetos | Ficha funcional, efectos pendientes | Incorporar recuperación de vida y energía, rompibles, contenido y bombas con pruebas de no duplicación. |
| Diálogo y cierre | Pendiente | Conectar al menos cinco interacciones, incluidas presentación y frase final. |
| Jefe y remate | Implementados en escenas aisladas | Integrar la arena con estados del nivel, acceso a Bazooka y cierre tras Defeat. |
| Arte, audio e interfaz de nivel | Parcial | Establecer paquete del barco, fondos, señalización y HUD común; validar escala y cámara. |

### Recorrido propuesto

Los nombres siguientes son roles de diseño. La decisión de usar una escena por tramo o agrupar tramos se toma al fijar el contrato de carga y persistencia. Las vistas previas sirven de referencia y de regresión.

| Orden | Tramo | Condición propuesta de avance |
| ---: | --- | --- |
| 1 | Tutorial | Coby presenta el objetivo. Completar movimiento, salto, ataque y guardia habilita la salida. |
| 2 | Exploración de cubierta | Cruzar el primer hueco y alcanzar el punto de reunión de Coby. |
| 3 | Primer encuentro | Superar el encuentro de espadas y registrar su estado una sola vez. |
| 4 | Encuentros mixtos | Resolver el avance frente a corpulento y pistolero; recoger una recompensa puede ayudar sin convertirse en requisito de salida. |
| 5 | Oleada | Completar el grupo requerido. Comprobar que la progresión de especiales permite usar Bazooka antes de entrar a la arena. |
| 6 | Arena de Alvida | Presentación, dos fases, Vulnerable y Bazooka válido. Abrir el cierre tras la derrota confirmada. |
| 7 | Cierre | Sostener `Defeat_08`, mostrar la frase de Luffy y confirmar que la partida terminó. |

### Etapas y aceptación

La primera entrega recomendada es **LEVEL-002**, con una transición real de build entre dos tramos de referencia y estado de partida coherente. La numeración posterior es una propuesta para decidir tras verificar esa base.

| Etapa | Alcance | Criterio de aceptación y prueba |
| --- | --- | --- |
| **LEVEL-002 · Flujo y estado** | Acordar la entrada, el tipo de transición, la identidad de cada tramo y la política de checkpoint. Conectar dos tramos provisionales con la misma sesión de partida. | Arrancar desde build, rechazar la salida antes de cumplir el objetivo, avanzar una vez y no retroceder. Probar carga y destino válidos, ausencia de duplicados, reaparición a ambos lados y reinicio completo. Verificar explícitamente qué conservan vida, defensa, energía, cooldown y desbloqueos, y qué se restablece según las reglas acordadas. |
| LEVEL-003 · Tutorial y exploración | Montar el jugador completo, Coby, primera cubierta y HUD de controles y especiales. | Un jugador nuevo completa el tutorial y cruza el hueco sin controles de diagnóstico. PlayMode cubre Coby, caída, checkpoint, cámara y visibilidad del objetivo. |
| LEVEL-004 · Piratas y oleadas | Conectar los tres tipos, objetivos y recompensa de oleada. | Cada enemigo requerido cuenta una vez; muerte y respawn no duplican actores ni drops. Pruebas de turnos, rebote, victoria de oleada y salida. |
| LEVEL-005 · Historia y objetos | Añadir las interacciones narrativas y los objetos funcionales previstos. | Cinco interacciones accesibles, presentación y frase final, curación gradual, energía y daño ambiental con límites y persistencia. Probar activación única, recogida y reinicio. |
| LEVEL-006 · Alvida y cierre | Conectar arena, progresión de especiales y destino final. | Llegar a Alvida desde el build sin carga manual. Probar fases, que un fallo deje Vulnerable y permita reintentar, un único `Defeated` y persistencia de `Defeat_08` durante el cierre. |
| LEVEL-007 · Arte y aceptación de nivel | Aplicar arte, audio, señalización y HUD final; ajustar composición sin cambiar las mecánicas validadas. | Dos recorridos de build de principio a fin. Uno normal y otro con caída, pérdida de vida y fallo de Bazooka. Verificar encuadres, oclusión, progreso, diálogos y desenlace; repetir EditMode y PlayMode. |

## Pruebas y recorrido de auditoría

| Ejecución | Resultado | Alcance |
| --- | ---: | --- |
| EditMode completo de LEVEL-001 | 155/155 | Corrida de auditoría recuperada, en Unity 6000.6.7f1. |
| PlayMode completo de LEVEL-001 | 161/161 | Corrida de auditoría recuperada, incluidas las regresiones de movimiento, Coby, piratas, Alvida y los tres especiales. |
| Sonda de cámara y recorrido de LEVEL-001 | 2/2 | Corrida al retomar el trabajo. Abrió las nueve escenas y ejecutó el recorrido de entrada. La sonda registró explícitamente el error conocido del Idle de Alvida y continuó el inventario. |
| PlayMode con cámara de 003C | 5/5 | Histórico. Incluye el remate auténtico de Bazooka y la permanencia de la pose final. |

[EditMode](../Logs/LEVEL-001/EditMode.xml) · [PlayMode](../Logs/LEVEL-001/PlayMode.xml) · [Sonda final](../Logs/LEVEL-001/Sonda-final.xml) · [Inventario de objetos en ejecución](../Logs/LEVEL-001/camara-final/escenas-runtime.txt)

La primera corrida de la sonda aprobó el recorrido y se detuvo al detectar `AnimationEvent has no function name specified` en `AlvidaIdlePreview`. Se localizó la entrada con `functionName` vacío en el clip `ALVIDA-002/Alvida_Idle.anim`. La segunda corrida registró el mismo defecto, abrió las demás escenas y no encontró otro error inesperado en la carga inspeccionada. La incidencia queda pendiente; el clip y la escena se conservaron. [Resultado inicial](../Logs/LEVEL-001/Sonda.xml) · [Clip de la vista de arte](../Assets/_Game/Art/Characters/Alvida/ALVIDA-002/Alvida_Idle.anim)

La sonda abrió el índice 0 de build en PlayMode. Tras aterrizar en (−1,62; −0,23), movió a Luffy con D hasta X 6,91 y saltó con D + Espacio. Tocó la cubierta central en X 9,77 y detuvo el recorrido en X 11,70 con **100 HP y tres vidas**. La captura muestra a Coby y los tres espadachines durante la aproximación. No se probó una ruta completa derrotando a todos los enemigos. El bloqueo se determinó por la configuración y el código de salida: el encuentro puede terminar y soltar su ficha, pero no existe una transición de juego a la arena. Las cargas posteriores de los previews fueron deliberadas en la sonda. No se ejecutó un binario de distribución. [Registro del recorrido](../Logs/LEVEL-001/camara-final/recorrido-runtime.txt) · [Cubierta central](../Logs/LEVEL-001/camara-final/Recorrido-cubierta-central.png)

La cámara registró el salto de combate con `Luffy_CombatWalk_02`, y la patada con `Luffy_AirKickExtended_04` y extensión activa. La escala se mantuvo en (1,1,1). La pose de salto provisional sigue visible; la comprobación no reprodujo el antiguo encogimiento global ni la pierna fija. Las capturas corresponden al render de la cámara y la revisión del HUD se hizo en código. [Salto de combate](../Logs/LEVEL-001/camara-final/Luffy-salto-combate.png) · [Patada aérea](../Logs/LEVEL-001/camara-final/Luffy-patada-aerea.png) · [Arena de Bazooka cargada aparte](../Logs/LEVEL-001/camara-final/BazookaCombatPreview.png)

LEVEL-002 queda como propuesta. No se modificaron escenas, scripts funcionales ni ajustes de build, y no se prepararon cambios en el índice.
