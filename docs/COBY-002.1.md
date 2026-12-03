# COBY-002.1 — Seguimiento de Luffy y persecución enemiga

## Seguimiento

Coby inicia detrás de Luffy en (−4,15; −1,15) de PrototypeMovement. Empieza a seguirlo a más de 3 unidades de separación horizontal y se detiene a 2,5. La distancia mínima de 2 unidades se aplica como límite inferior al ajustar la distancia ideal en el Inspector. Si Luffy cruza su posición, Coby espera a que vuelva a superar el umbral por el otro lado. Este margen evita que intente corregir cada pequeño movimiento. Sigue a 3,4 unidades/s y, desde 4 unidades de separación, recupera distancia a 4,25 unidades/s. La dirección cambia al caminar, observar o reaccionar a una amenaza.

La prioridad es Scared, Observe, Follow e Idle. Scared conserva la pausa y la secuencia de cobertura. Observe termina 0,8 s después de la última señal válida. Cuando terminan ambas pausas o Luffy vuelve a estar disponible tras reaparecer, Coby calcula su destino con la posición actual de Luffy.

ObserverMotor conserva el barrido de obstáculos y las comprobaciones de apoyo antes de cada paso. Se detiene ante paredes, bordes y saltos que el motor horizontal no puede resolver. La ruta de esta etapa cubre superficies continuas. Los huecos entre plataformas quedan pendientes de una navegación apropiada. Coby conserva la ausencia de collider de combate y de receptor de daño.

## Diagnóstico de persecución

Antes del ajuste, PirateSwordsman reevaluaba continuamente el mismo radio de adquisición de 5 unidades y la misma zona del encuentro de 9 unidades, centrada en x = 11,55. El borde izquierdo de la zona está cerca de x = 2,55. Al cruzarlo, el espadachín liberaba el turno, frenaba y volvía a Idle en el mismo paso. La reproducción automatizada adquirió a Luffy en x = 4,1 y observó Idle al retroceder a x = 2,2, con Coby habilitado. Coby carece de collider y no puede bloquear el rayo de visión. También existía abandono inmediato ante una pérdida de visión a la misma altura.

La adquisición conserva 5 unidades y la zona original. Un espadachín que adquirió a Luffy mantiene el objetivo hasta 7 unidades y dentro de 3 unidades adicionales alrededor de la zona. Fuera de esos límites se detiene y libera el turno. Olvida el objetivo tras 1 s fuera. Si hay una obstrucción de visión, espera hasta 0,8 s y puede reanudar la marcha si recupera visión. La navegación y los saltos siguen usando el motor existente. El coordinador conserva su límite y sus intervalos. Se mantienen el daño, la salud, las animaciones y el resto del balance.

## Archivos

Se modificaron CobyObserver.cs, NearbyCombat.cs, ObserverMotor.cs, ObserverPresentation.cs, CobyObserver.prefab, PrototypeMovement.unity, PirateSwordsman.cs, SwordsmanEncounter.cs, CobyAssetTests.cs y LuffyMovementTests.cs. Los PNG y sus metadatos de importación corresponden a COBY-002.

## Validación manual en Game View

1. Desde el inicio de PrototypeMovement camina a la derecha y detente. Coby debe recuperar distancia y pararse cerca de 2,5 unidades. Cambia de dirección, cruza su posición y espera a que vuelva a seguirte. Cerca de un borde debe quedarse en la cubierta.
2. Ataca al objetivo de entrenamiento a una distancia segura. Comprueba Look, acerca una amenaza para observar ScaredCover y deja que pase. Coby debe volver a seguir a Luffy.
3. Activa a un espadachín a la derecha y retrocede por el tramo de Coby. Repite deshabilitando CobyObserver en la jerarquía. Verifica que la marcha continúe al cruzar x = 2,55 y cese si te alejas del área ampliada. Opcionalmente añade un obstáculo en Play, quítalo tras una pausa breve y observa la reanudación.
4. Reaparece tras perder una vida y prueba el seguimiento. Tras Game Over, usa R y comprueba la posición inicial de Coby.

## Resultados

En la reproducción previa, la prueba de PlayMode reprodujo el cambio a Idle al cruzar el límite antiguo. Tras la corrección, Unity 6000.6.7f1 ejecutó las suites completas en una copia temporal. Pasaron **115/115 EditMode y 101/101 PlayMode**, sin fallos ni omisiones. La comparación posterior del mismo recorrido con Coby habilitado y deshabilitado pasó en ambos casos. También pasaron la obstrucción temporal, el abandono fuera del alcance, el seguimiento en ambos sentidos, la evitación de obstáculos y bordes, así como las regresiones de combate y persistencia.
