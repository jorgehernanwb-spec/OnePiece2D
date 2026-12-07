# ALVIDA-007 — Energía y progresión de poderes especiales

La escena aislada `AlvidaCombatPreview` muestra el medidor de energía especial de Luffy y el estado individual de Pistol, Gatling Gun y Bazooka. Los botones «Gasto de prueba» permiten inspeccionar consumo, recarga y desbloqueo. Solo registran el gasto de prueba y la progresión. La escena conserva su panel de combate de Alvida y el HUD del nivel principal continúa con sus indicadores habituales.

## Ajuste provisional

La referencia de balance actual es la resistencia de guardia de Luffy, con un máximo de 100, una espera de 1 s y una recuperación de 20 unidades/s. La patada aérea elástica se rearma al aterrizar. El medidor especial usa parámetros propios para que su recuperación sea más lenta y los poderes puedan espaciarse con recargas individuales.

| Parámetro | Valor provisional |
| --- | ---: |
| Capacidad inicial y máxima | 100 PE |
| Espera tras un lanzamiento aceptado | 1,25 s |
| Recuperación pasiva | 12 PE/s |
| Pistol | 20 PE y 2 s de recarga |
| Gatling Gun | 35 PE y 4 s de recarga |
| Bazooka | 50 PE y 6 s de recarga |

La configuración se aplica al crear el estado de una partida. La recuperación y las recargas se calculan con tiempo de juego escalado. Un intento rechazado deja intactos el medidor, los temporizadores y la progresión. La energía no excede su capacidad y un coste configurado no puede superar el máximo. El consumo y la recuperación especial son independientes de Shift y su resistencia.

## Lanzamiento y persistencia

`SpecialEnergy` calcula el saldo y la recuperación. `SpecialPowerState` combina ese saldo con el orden de primera utilización y los tiempos de recarga por poder. Primero queda habilitado Pistol, luego solo Gatling Gun y después solo Bazooka. El primer lanzamiento aceptado de Bazooka habilita los tres en cualquier orden, sujetos a saldo y a su propia recarga.

`LuffySpecialPowers` expone el estado de cada técnica y `TryCommitLaunch` para que el futuro ataque confirme un lanzamiento válido. El ataque debe llamar a ese método una vez, después de verificar si puede lanzarse, y continuar solo si se acepta. Un lanzamiento confirmado cuenta como uso aunque falle el impacto. El golpe real será responsable de su hitbox y de emitir la entrega correspondiente. Durante la recuperación tras perder una vida, Luffy no puede confirmar lanzamientos.

`RunProgress` conserva el saldo, el orden y las recargas durante la partida. Cambiar de encuentro, cambiar de fase de Alvida, reiniciar el encuentro en el panel o reaparecer tras perder una vida conserva el estado. Una partida nueva obtiene un `RunProgress` nuevo con el medidor lleno, sin recargas pendientes y con Pistol como primer requisito. Se sigue el alcance de persistencia en memoria del prototipo.

## Remate de Alvida

`AlvidaFinisherFunding` consulta si la jefa está en Vulnerable. Si Luffy todavía está en la secuencia inicial, cubre el déficit únicamente del próximo requisito, sea Pistol, Gatling Gun o Bazooka. Completada la secuencia, cubre únicamente el déficit de Bazooka. El lanzamiento consume el saldo disponible hasta el coste y la reserva cubre la diferencia sin aumentar la energía almacenable. El apoyo continúa mientras Alvida siga vulnerable, de modo que un intento fallido pueda repetirse al vencer la recarga individual.

Llegar a Vulnerable con cero energía o sin poderes utilizados tiene una salida que mantiene el orden. También se conserva cualquier recarga pendiente al entrar en Vulnerable. El apoyo deja de estar disponible al reiniciar el encuentro, salir de él o derrotar a la jefa. Confirmar un lanzamiento en el sistema de recursos deja a Alvida vulnerable con 1 HP. Su derrota sigue dependiendo de recibir un impacto real con `HitDelivery.Bazooka`.

## Dependencias pendientes

Quedan pendientes el lanzamiento y las hitboxes reales de las tres técnicas, su entrada de jugador, su arte y animaciones, el balance definitivo y la integración del HUD en el nivel. La futura implementación deberá conectar cada técnica al punto de confirmación y comprobar que se puede lanzar incluso cuando el blanco vulnerable absorbe los impactos de las técnicas previas.

## Pruebas

EditMode cubre consumo, recuperación, recargas, orden, disponibilidad libre, reserva, persistencia y referencias de escena. PlayMode cubre la independencia de la guardia, cambio de fase, reinicio de encuentro, reaparición, partida nueva y reintento de Bazooka durante Vulnerable.

Unity 6000.6.7f1 ejecutó las suites completas en modo por lotes en una copia temporal. Pasaron **133/133 EditMode** y **135/135 PlayMode**, con cero fallos, omisiones o resultados inconclusos. Se añadieron siete casos de EditMode y cuatro de PlayMode. Pasaron las regresiones de Luffy, Coby, los tres piratas y Alvida. Los XML y registros están en `Logs/ALVIDA-007/`. La carga de la escena y su lógica se verificaron por lotes. La presentación gráfica queda sin inspección interactiva.
