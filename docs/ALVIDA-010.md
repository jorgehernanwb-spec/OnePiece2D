# ALVIDA-010 — Bazooka y remate final

`Assets/_Game/Scenes/BazookaCombatPreview.unity` reúne las tres técnicas y a Luffy, el blanco de entrenamiento, Alvida y Coby. **U** activa Bazooka y es configurable mediante `Launch Binding` en `LuffyBazooka`. Se conservan **L** para Pistol, **I** para Gatling Gun, **J/K** para ataques básicos y **Shift** para guardia. El panel de Alvida permite aplicar daño normal de prueba para llegar a Vulnerable o reiniciar el encuentro. Los lanzamientos de las técnicas se realizan mediante sus controles reales.

## Parámetros y fases

| Parámetro | Valor provisional |
| --- | ---: |
| Daño | 65 HP |
| Alcance máximo desde Luffy | 3,00 unidades |
| Borde cercano y altura de la caja | 0,45 y 0,82 unidades |
| Preparación | 0,50 s |
| Extensión dentro de la ventana activa | 0,08 s |
| Ventana activa total, incluida la extensión | 0,15 s |
| Retracción y recuperación | 0,20 y 0,30 s |
| Reacción en enemigos comunes | Knockback de 0,28 s, con empuje horizontal inicial de 0,24 unidades |
| Coste y recarga | 50 PE y 6 s |

Los valores del ataque se configuran en el Inspector. El empuje se limita a 0,35 unidades y se entrega al receptor para que use sus reglas de reacción y colisión. Bazooka toma el turno de ataque exclusivo de Luffy y fija su orientación al arrancar. Durante Preparación, los brazos de prueba retroceden. En Extensión crece la caja frontal, que continúa al alcance completo en Impacto. Retracción cierra la caja y devuelve los brazos al reposo. Recuperación libera el control al terminar. Unity cuantiza las ventanas a pasos de física y reserva al menos una muestra a alcance completo. El ataque usa el Rigidbody2D de Luffy como origen y conserva su gravedad, sus colisiones y su desplazamiento causado por golpes externos.

## Energía, progresión y remate

Bazooka exige que Pistol y Gatling Gun se hayan lanzado válidamente, que Luffy esté de pie y apoyado, y que el turno de ataque esté libre. `TryCommitLaunch` contabiliza el coste y la recarga al iniciar Preparación. Después del primer Bazooka válido las tres técnicas se pueden elegir en cualquier orden según su carga y coste. Una pulsación rechazada no altera la energía ni la progresión. La reaparición o el reinicio del encuentro conservan los datos de la partida. Derrota, reaparición, pérdida de apoyo o desactivación cancelan los impactos pendientes y liberan el turno. Una interrupción posterior al lanzamiento conserva el gasto y la recarga.

La caja física de Bazooka emite `HitDelivery.Bazooka` a través de `AttackHitbox`. La lista de receptores se inicia una sola vez para toda la Extensión y el Impacto. El filtro conserva equipo, disponibilidad y dirección frontal, deduplica colliders y deja a Coby fuera del daño. Los ataques normales, Pistol y Gatling pueden abrir la vulnerabilidad. Si el propio Bazooka lleva a Alvida a 1 HP, la deja vulnerable y el remate necesita otro impacto. Alvida llega a 0 HP únicamente si la hitbox conecta cuando ya está vulnerable. En ese momento el contrato de ALVIDA-006 emite `Defeated` una vez y mantiene detenidos el movimiento y los ataques de la jefa.

Si Bazooka falla, Alvida permanece a 1 HP y el jugador puede reintentar al terminar la recarga. `AlvidaFinisherFunding` cubre el déficit de la técnica exigida por la secuencia y después el de Bazooka mientras la jefa siga vulnerable. La reserva se aplica al confirmar el lanzamiento y conserva las recargas, incluso después de una interrupción. El panel muestra `Derrotada` tras el impacto final.

## Arte y limitaciones

El panel y las líneas de los dos brazos son indicadores temporales. `PhaseChanged`, `PhaseProgress`, `Facing`, `Shoulder`, `Fist` e `ImpactArea` quedan disponibles para sincronizar los sprites definitivos. Quedan pendientes las poses y efectos finales y la conexión del evento de victoria con el progreso del nivel principal. Pistol, Gatling Gun y el comportamiento de Alvida se reutilizan tal como quedaron en las entregas anteriores.

## Pruebas

EditMode verifica la escena y la geometría gradual y reflejada. PlayMode verifica la secuencia real, los costes y la recarga, el daño y la dirección, los colliders múltiples, a Coby, la guardia, la cancelación en reaparición, la vulnerabilidad, el remate por impacto y el reintento con reserva.

Unity 6000.6.7f1 ejecutó las suites completas en modo por lotes en una copia temporal. Pasaron **143/143 EditMode** y **149/149 PlayMode**, con cero fallos, omisiones o resultados inconclusos. Se añadieron tres casos de EditMode y cinco de PlayMode. Pasaron las regresiones de Luffy, Coby, los tres piratas y Alvida. Los informes están en `Logs/ALVIDA-010/`. Se verificaron la carga y la lógica de la escena. La presentación gráfica quedó sin inspección interactiva.
