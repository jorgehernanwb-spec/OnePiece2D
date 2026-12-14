# ALVIDA-009 — Gomu Gomu no Gatling Gun

`Assets/_Game/Scenes/GatlingCombatPreview.unity` contiene a Luffy, un blanco de entrenamiento, Alvida y Coby. **L** dispara Pistol y **I** activa Gatling Gun. La entrada de Gatling se configura con `Launch Binding` en `LuffyGatlingGun`. Los indicadores muestran la fase, la duración relativa, el número de golpe, el brazo y la caja frontal. Los gastos de prueba están desactivados en esta escena para que la secuencia dependa de los lanzamientos reales.

## Parámetros provisionales

| Parámetro | Valor |
| --- | ---: |
| Golpes por ráfaga | 8 |
| Daño por golpe | 5 HP |
| Máximo por objetivo | 40 HP |
| Alcance frontal desde Luffy | 1,85 unidades |
| Borde cercano | 0,35 unidades |
| Altura de la caja | 0,55 unidades |
| Altura central y separación por brazo | 0,12 y ±0,08 unidades |
| Preparación y recuperación | 0,16 y 0,24 s |
| Extensión e impacto por golpe | 0,06 y 0,04 s |
| Coste y recarga | 35 PE y 4 s |

La ejecución nominal dura 1,20 s y las fases se cuantizan a pasos de física. El alcance es menor que las 3,20 unidades de Pistol. Gatling puede acumular más daño si el objetivo permanece al alcance a lo largo de la ráfaga. Cada golpe usa la altura de su brazo alternado y transmite 5 HP de daño estándar sin empuje horizontal.

## Combate y progresión

`LuffyGatlingGun` usa el mismo árbitro de combate y la misma hitbox de Luffy que Pistol y los ataques básicos. Captura la dirección al comenzar y abre y cierra una ventana por golpe. Al abrirla reinicia la lista de receptores de ese golpe. Varios colliders o pasos activos cuentan como un solo impacto por receptor en esa ventana. Los siguientes golpes tienen su propia lista. El filtrado conserva equipo, disponibilidad y dirección frontal. Coby queda fuera del daño.

Gatling requiere un lanzamiento válido de Pistol y que este ya haya liberado el turno de ataque. El arranque requiere suelo, postura de pie, guardia desactivada y el turno de ataque libre. El lanzamiento autorizado llama una vez a `TryCommitLaunch`. Gasta 35 PE, empieza la recarga y deja Bazooka como siguiente requisito de la progresión. Mientras Bazooka siga pendiente, la escena permite un Pistol y un Gatling por partida nueva. Las pulsaciones rechazadas se descartan. Gatling mantiene la exclusión hasta acabar la recuperación o cancelarse, y conserva el comportamiento de L, J, K y Shift fuera de su ejecución.

El daño no letal permite terminar la ráfaga mientras Luffy conserve el control y esté apoyado. La derrota, reaparición, pérdida de apoyo o desactivación de la técnica cancela los golpes restantes, cierra la hitbox y libera el control. Una ráfaga que ya empezó conserva su gasto, recarga y avance de progresión aunque se interrumpa.

## Presentación pendiente

La escena usa rectángulos, texto y una barra de fase como indicadores. `PhaseChanged`, `PhaseProgress`, `Punch`, `Arm`, `Facing` e `ImpactArea` exponen los puntos de sincronización para el futuro arte. Quedan pendientes los sprites de preparación, los dos brazos alternados, la recuperación, Bazooka y la integración al nivel principal.

## Pruebas

EditMode verifica la escena y el reflejo de la caja de ambos brazos. PlayMode comprueba la progresión real desde Pistol, el coste y la recarga, ocho ventanas alternadas, la deduplicación, el alcance, Coby, la disponibilidad del receptor, el daño acumulado a Alvida, la compatibilidad con los controles y la cancelación por derrota.

Unity 6000.6.7f1 ejecutó las suites completas en modo por lotes en una copia temporal. Pasaron **140/140 EditMode** y **144/144 PlayMode**, con cero fallos, omisiones o resultados inconclusos. Se añadieron tres casos de EditMode y cuatro de PlayMode. Pasaron las regresiones de Luffy, Coby, los tres piratas y Alvida. Los informes están en `Logs/ALVIDA-009/`. La carga y la lógica de la escena se verificaron por lotes. La presentación gráfica queda sin inspección interactiva.
