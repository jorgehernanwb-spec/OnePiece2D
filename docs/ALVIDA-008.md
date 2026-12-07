# ALVIDA-008 — Gomu Gomu no Pistol

La escena independiente `Assets/_Game/Scenes/PistolCombatPreview.unity` contiene a Luffy, un objetivo de entrenamiento, Alvida y Coby. Luffy empieza mirando hacia el objetivo. Para apuntar a Alvida puede girar hacia la izquierda. El control inicial es **L** y se configura con el campo `Launch Binding` de `LuffyPistol`, que usa una ruta del Input System. El panel conserva los indicadores de energía y el control de Alvida, con los ataques automáticos de la jefa desactivados al iniciar la escena.

## Parámetros provisionales

| Parámetro | Valor |
| --- | ---: |
| Daño | 22 HP |
| Borde frontal del alcance desde el hombro | 3,20 unidades |
| Inicio de la zona de impacto | 0,48 unidades delante del hombro |
| Altura de la zona | 0,60 unidades |
| Altura del hombro desde el origen físico | 0,18 unidades |
| Retroceso del puño durante la preparación | 0,32 unidades desde su posición de reposo |
| Coste y recarga de Pistol | 20 PE y 2 s |

| Fase | Tiempo | Trayectoria y daño |
| --- | ---: | --- |
| Preparación | 0,18 s | El puño retrocede desde el reposo. |
| Extensión | 0,10 s | El puño recorre la trayectoria hasta el extremo frontal. |
| Impacto | 0,10 s | La hitbox cubre el corredor barrido por el puño y evalúa impactos por paso de física. |
| Retracción | 0,14 s | El puño vuelve al reposo. La hitbox queda cerrada. |
| Recuperación | 0,20 s | Luffy termina el ataque y devuelve el control al jugador. |

Las fases se cuantizan al paso de física. El perfil expone tiempos, trayectoria horizontal, altura, alcance y daño en el Inspector. El hombro y el puño se calculan desde el Rigidbody2D y la dirección fijada al lanzar. Pistol usa el volumen físico de la trayectoria como parte de Luffy. No crea un proyectil.

## Combate, energía y controles

`LuffyPistol` toma una pulsación de Input System y decide el arranque en física, después del combate básico. Si Luffy está de pie y en tierra, sin guardia ni ataque incompatible, reserva el control de ataque y confirma el gasto con `TryCommitLaunch`. Una pulsación rechazada se descarta, incluso durante la recuperación. El primer lanzamiento válido consume 20 PE, inicia su recarga y deja Gatling Gun como próximo requisito. Un enemigo puede esquivar el golpe después del lanzamiento sin invalidar el gasto. Mientras Gatling Gun siga pendiente, la escena permite un Pistol por partida nueva, incluso si se reinicia solo el encuentro de Alvida.

`LuffyCombat` arbitra el acceso exclusivo a la hitbox. Durante Pistol, el motor pausa las órdenes de desplazamiento, salto y agachado. La gravedad, las colisiones, los empujes externos y los colliders de Luffy se conservan. Una derrota, reaparición o pérdida de apoyo cancela las fases restantes y libera el control. J y K conservan sus reglas fuera del ataque.

En Impacto, `AttackHitbox` filtra equipo, disponibilidad y posición frontal. Los colliders de un mismo receptor se deduplican durante todo el golpe. Pistol entrega daño estándar, por lo que puede bajar la salud de Alvida pero respeta su defensa de Vulnerable. Coby queda fuera de los receptores de daño.

## Presentación e integración pendiente

La vista de prueba dibuja un segmento entre el hombro y el puño, marca su extremo y sombrea el volumen de daño durante Impacto. La barra de energía de la escena muestra la disponibilidad de las técnicas. Para que la progresión de Pistol dependa de la ejecución real, esta escena deja desactivados los botones de gasto de prueba de ALVIDA-007.

Los sprites futuros pueden sincronizarse con `PhaseChanged`, `PhaseProgress`, `Facing`, `Shoulder` y `Fist`. Se necesitan poses específicas de preparación, extensión, impacto, retracción y recuperación, con el hombro alineado a la trayectoria. Quedan pendientes esos sprites, el ajuste visual definitivo, Gatling Gun, Bazooka y la integración con `PrototypeMovement`.

## Pruebas

EditMode cubre la escena, la trayectoria y la geometría reflejada. PlayMode cubre el lanzamiento con teclado, las fases, energía, recarga y progresión, los impactos frontal y múltiple, la exclusión de receptores detrás o fuera de alcance, la interacción con Coby, la vuelta al control y la cancelación en la reaparición.

Unity 6000.6.7f1 ejecutó las suites completas en modo por lotes en una copia temporal. Pasaron **137/137 EditMode** y **140/140 PlayMode**, con cero fallos, omisiones o resultados inconclusos. Se añadieron cuatro casos de EditMode y cinco de PlayMode. Pasaron las regresiones de Luffy, Coby, los tres piratas y Alvida. Los XML y registros finales están en `Logs/ALVIDA-008/`. La ejecución cubrió la carga y la lógica de la escena. La presentación gráfica queda sin inspección interactiva.
