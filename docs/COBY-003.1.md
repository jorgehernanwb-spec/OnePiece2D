# COBY-003.1 — Recuperación del seguimiento y corrección del miedo

## Diagnóstico en PrototypeMovement

Con Luffy al otro lado del hueco en x = 12,4 y el tirador de entrenamiento en x = 5, la prueba previa dejó a Coby en Scared en x = 4,23. El tirador es un receptor pirata con collider trigger. La consulta anterior lo registraba como peligro por proximidad en cada paso de física aunque no disparara. Eso renovaba el tiempo de miedo y suspendía el seguimiento antes de que pudiera planificar el salto. Los ataques y proyectiles se observan por separado.

PirateSwordsman, PirateBrawler y PirateGunner seleccionan a LuffyDefense. Coby no tiene collider, receptor de daño ni turno de combate. La comparación de PlayMode mantiene al espadachín fuera del encuentro con Coby activo, desactivado o en Scared y comprueba la adquisición cuando Luffy entra en la zona.

## Corrección

- NearbyCombat separa la observación del peligro inmediato. La proximidad de un pirata requiere un collider sólido, una diferencia de altura de sus pies de hasta 0,55 unidades y visibilidad sin terreno interpuesto. Las hitboxes activas pueden asustar cuando pasan cerca. Un trigger de entrenamiento inactivo queda fuera de la amenaza por proximidad.
- CombatProjectile expone una consulta de trayectoria que utiliza los datos del vuelo ya calculados. Coby comprueba si la bala se aproxima de verdad, el tramo restante y un horizonte de 0,14 s. Una bala que ya pasó deja de renovar el miedo. Se conservan el filtro por terreno y el margen de salida de 0,22 unidades.
- CobyObserver mantiene una cobertura mínima de 0,75 s y espera 0,65 s después de la última amenaza. Mantiene Scared mientras una amenaza válida siga presente. Tras incorporarse, vuelve a calcular el destino desde la posición de Luffy y descarta el rechazo anterior. Los intentos fallidos se cachean para la misma posición de despegue y los mismos pies de destino, con tolerancia de 0,2 unidades. Un cambio de recorrido o la salida de Scared permite reintentar. La ruta aérea mantiene las verificaciones de COBY-003.
- ObserverMotor expone el motivo de la última decisión de salto. NearbyCombat.CurrentThreat identifica la fuente durante el muestreo. CobyObserver.LastDangerTime, FollowDestination y RouteRejected ayudan a identificar una pausa en Play Mode.

## Archivos

CombatProjectile.cs, CobyObserver.cs, NearbyCombat.cs, ObserverMotor.cs y LuffyMovementTests.cs. Los 36 sprites y el balance de los personajes se conservan.

## Validación en Game View

1. En PrototypeMovement, avanza hacia la derecha por el tirador morado de x = 5. Comprueba que Coby pasa mientras el tirador está inactivo.
2. Cruza el hueco entre x = 8 y x = 9,2. Espera en la cubierta central cerca de x = 12,4 y observa Jump, Fall y Land.
3. Haz pasar una bala cerca de Coby o acerca un pirata por cubierta. Comprueba la cobertura y la incorporación. En el depurador puedes leer CurrentThreat y LastDangerTime. Si Coby espera junto a un borde, comprueba FollowDestination, RouteRejected y LastTraversalDecision.
4. Repite con Coby desactivado en Play. Compara las activaciones a partir de las posiciones de Luffy y conserva los encuentros y el terreno de la escena.

## Resultados

Unity 6000.6.7f1 completó 118/118 EditMode y 109/109 PlayMode, sin fallos ni omisiones. Con el tirador inactivo presente, Coby cruzó el hueco y llegó a Land en (9,90; −1,15), mientras Luffy esperaba en x = 12,4. Pasaron el peligro inmediato, la salida de ScaredCover, el seguimiento, la comparación de activación del espadachín, la neutralidad y las regresiones de combate y persistencia. Queda pendiente la revisión visual en Game View.
