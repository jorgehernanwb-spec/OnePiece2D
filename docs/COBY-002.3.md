# COBY-002.3 — Neutralidad física y detección enemiga

## Diagnóstico

CobyObserver y Coby Visual usan Ignore Raycast. El cuerpo es cinemático y ninguno de los dos objetos tiene Collider2D. ScaredCover solo cambia el sprite y flipX. No hay DamageReceiver, hitbox ni registro en el coordinador. La neutralidad se aplica a cualquier enemigo o proyectil mediante la ausencia de una forma física, sin excepciones por personaje. ObserverMotor conserva sus consultas de avance y apoyo en Default.

En PrototypeMovement el pistolero de la cubierta oeste empieza en x = −7,8 con Require Initial Approach. Detect lo mantiene en Idle si Luffy todavía está fuera de 5,5 unidades en el primer acercamiento, aunque el disparo pueda llegar a 17,5. Una vez activado, la línea de tiro se evalúa con un CircleCast desde la boca del arma, sin triggers y con la máscara de terreno. Detect usa distancia y zona para adquirir. La comprobación HasSight del motor usa un rayo sin triggers para otras acciones como GunBash. Los avisos del disparo requieren una cámara activa y pueden mostrarse fuera de pantalla. La pantalla por sí sola no invalida Aim.

En el espadachín, las paradas por terreno y por límites siguen siendo válidas. COBY-002.2 ya corrigió el límite occidental que cortaba el retroceso tras cruzar x = −0,45. El caso de esta etapa reutiliza ese recorrido con Coby activo e inactivo y añade persecución hacia el este con Coby en la trayectoria. Las barras de entrenamiento son triggers y no son terreno para la navegación. En la primera reproducción hacia el este, Luffy quedó en x = 8,85, dentro del hueco entre el borde oeste (x = 8) y el inicio de la cubierta central (x = 9,2). Cayó y reapareció en x = −1,62. El registro mostró al espadachín apoyado, con visión libre y en Idle en x = 5,49, tras perder a Luffy como objetivo válido. El escenario de cubierta continua comprueba ambos pasos sin alterar el hueco. Los registros están en la salida de pruebas.

## Cambios

Se amplió CobyAssetTests para comprobar toda la jerarquía, incluidos hijos inactivos. Se añadieron recorridos a LuffyMovementTests para comparar la activación, el disparo y la protección frente a una pared real, así como el paso de espadachín y corpulento por la posición de Coby y el ataque posterior. La validación conserva los recorridos de borde, plataforma, proyectiles, golpes, persistencia y ScaredCover de etapas anteriores. El código de producción conserva las reglas de adquisición, navegación y combate ya aprobadas.

## Validación en Game View

1. Abre PrototypeMovement en Play. Con el pistolero occidental en x = −7,8, coloca a Luffy en x = −2,15 y observa Idle con la cubierta despejada. Muévelo a x = −2,65. Con Coby entre ambos, el pistolero debe apuntar, disparar y completar el impacto. Observa que Coby puede agacharse cuando pasa la bala. Repite con CobyObserver desactivado. Una pared sólida entre Luffy y el cañón sí debe impedir el disparo.
2. Activa la persecución de un espadachín y retrocede desde x = 5,1 hacia x = −5,8. Cuando llegue a Coby, debe poder cruzar su posición aunque esté asustado. Al salir del área ampliada hacia x = −8,1, el espadachín debe dejar la persecución.
3. Para repetir hacia el este, coloca a Luffy en x = 7,35, al atacante en x = 3,7 y a Coby en x = 5,15. Repite con un espadachín y con el corpulento. Comprueba que ambos pueden pasar y alcanzar su distancia de ataque.

## Resultados

Unity 6000.6.7f1 ejecutó **115/115 EditMode y 105/105 PlayMode**, sin fallos ni omisiones en la ejecución final. En ambos recorridos del pistolero hubo visión libre y estado Idle fuera del primer acercamiento. Dentro del umbral hubo Aim, disparo e impacto de 12 HP, con Coby activo e inactivo. Con Coby activo, el proyectil activó ScaredCover y siguió hasta Luffy. Una pared sólida lo impidió. El espadachín y el corpulento cruzaron Coby sobre cubierta continua, atacaron luego a Luffy y no desplazaron a Coby mientras estaba en cobertura. También pasaron el recorrido occidental con y sin Coby, la pérdida legítima del objetivo, los obstáculos, la persistencia y las regresiones de combate. La revisión interactiva en Game View queda pendiente.
