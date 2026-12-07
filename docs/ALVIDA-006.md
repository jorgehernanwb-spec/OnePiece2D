# ALVIDA-006 — Salud y fases de Alvida

La jefa está conectada a `Assets/_Game/Scenes/AlvidaCombatPreview.unity`. Su panel de prueba muestra salud, estado y ataque. La rotación automática empieza activa y se puede desactivar para lanzar cada golpe desde el panel. El botón de daño de prueba aplica 100 HP de daño normal. El reinicio recupera la salud y las posiciones iniciales de ambos actores, además de la resistencia de guardia de Luffy. La escena sigue fuera del nivel principal.

## Parámetros y estados

| Estado | Condición y comportamiento |
| --- | --- |
| Fase 1 | Empieza con 750 HP configurables. Hasta el 50 % inclusive alterna Sweep, Smash e Impact con los tiempos de ALVIDA-005. |
| Transición a Fase 2 | Al bajar del 50 %, cancela el golpe en curso y pausa el avance y los ataques durante 0,60 s. La salud sigue recibiendo daño. |
| Fase 2 | Retoma la rotación y reduce la recuperación de Smash e Impact al 80 %. Con los valores originales pasan de 0,58 a 0,464 s y de 0,70 a 0,56 s antes del redondeo al paso de física. |
| Vulnerable | El daño mantiene un mínimo configurable de 1 HP. Al llegar al mínimo, cancela el ataque y queda inmóvil. Si un golpe grande lleva la salud directamente al mínimo, este estado tiene prioridad. |
| Derrotada | Un impacto válido de Bazooka durante Vulnerable reduce la salud a cero y emite el evento `Defeated` una vez por enfrentamiento. |

La transición tiene una única entrada por enfrentamiento. Las anticipaciones, ventanas activas, daño base, guardia, velocidad de 1,55 unidades/s y parada a 1,80 unidades reutilizan el combate y el motor de ALVIDA-005. El combate conserva un único ataque activo y aplica la escala de recuperación al iniciar el golpe. El reinicio limpia la transición pendiente y restablece el orden de rotación.

## Daño e integración de Bazooka

`AlvidaBoss` recibe `AttackHit` mediante el contrato `DamageReceiver` en el equipo enemigo. El `AttackHitbox` existente registra el receptor una vez por ataque, incluso con varios colliders o varios pasos activos. Durante Vulnerable la jefa sigue disponible para la detección de impactos y filtra su entrega. El daño común queda en el mínimo y solo una entrega positiva y finita `HitDelivery.Bazooka` completa la derrota. Un impacto etiquetado antes de Vulnerable se procesa como daño común, y el golpe que abre la vulnerabilidad nunca completa la derrota.

La rama tiene combos de puño y patada, barrido, patada aérea elástica y resistencia de guardia. La patada aérea se rearma al aterrizar sin coste de energía. No hay tres poderes especiales implementados ni un medidor de energía de técnicas en esta versión. `HitDelivery.Bazooka` reserva la identificación que debe emitir el ataque verdadero después de validar su lanzamiento y conectar con su hitbox. Las pruebas envían esa entrega a través del contrato de daño para verificar la señal de derrota. La escena carece de un control que simule el remate.

Para la futura integración, se propone que, al entrar en Vulnerable, el encuentro garantice un intento de Bazooka aunque el medidor esté por debajo de su coste. Si el lanzamiento falla, debe poder reponer solo lo necesario para otro intento después de la recuperación, mientras la jefa siga vulnerable. La reserva se limita al remate y al enfrentamiento actual. El sistema de energía futuro deberá invalidarla al derrotar a Alvida, reiniciar o salir del combate. Quedan pendientes el coste, el desbloqueo y la política definitiva de recarga.

## Dependencias pendientes

Faltan los ocho PNG originales de Walk y los clips reales de combate. También quedan pendientes el ataque y la energía de Bazooka, la conexión de la señal de derrota con el progreso del nivel y los efectos finales. El Idle y la preparación de Walk se conservan.

## Pruebas

EditMode comprueba la configuración serializada y la compatibilidad del contrato de entrega. PlayMode verifica un puño real de Luffy con dos colliders, el umbral del 50 %, la transición única y el bloqueo ofensivo, la recuperación por fase, el mínimo de salud, la entrega de Bazooka y el reinicio.

Unity 6000.6.7f1 ejecutó las suites completas en modo por lotes en una copia temporal. Pasaron **126/126 EditMode** y **131/131 PlayMode**, con cero fallos, omisiones o resultados inconclusos. Se añadieron dos casos de EditMode y seis de PlayMode. Pasaron también las regresiones de Alvida, Luffy, Coby y los tres piratas. Los XML y registros finales están en `Logs/ALVIDA-006/`. La ejecución comprobó la carga y la lógica de la escena, sin inspección gráfica interactiva.
