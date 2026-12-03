# COBY-002 — Integración visual y reacción de miedo

El prefab CobyObserver usa los 24 PNG suministrados. ObserverPresentation enlaza Idle (6), Walk (8), Look (4) y ScaredCover (6) a 8 fotogramas/s. Idle, Walk y Look se reproducen en bucle. ScaredCover avanza de 01 a 06, sostiene 06 y vuelve de 06 a 01 al despejarse el peligro. Si el peligro regresa durante la salida, Coby vuelve a cubrirse desde el fotograma alcanzado. El marcador de COBY-001 se retiró del prefab.

## Estados y detección

Scared tiene prioridad sobre Observe y ambos tienen prioridad sobre la patrulla. Scared detiene la marcha, gira hacia la señal de peligro y mantiene la pose sin cambiar la posición. Tras 0,65 s sin peligro comienza a incorporarse. Luego vuelve a Observe si sigue habiendo combate a una distancia segura, o recupera el tramo pendiente o Idle.

NearbyCombat usa los receptores de la facción pirata, hitboxes activas de ambos bandos, la señal de combate de Luffy y proyectiles activos. El radio de miedo para un pirata, un ataque o un combate inmediato es 0,85 unidades alrededor del torso de Coby. El radio del proyectil también es 0,85. Mientras Coby está asustado, cada umbral aumenta 0,22 para evitar cambios repetidos en el límite. La detección de proyectiles se consulta cada 0,06 s. Observe conserva las distancias de COBY-001, 6 unidades hacia Luffy y 2,5 hacia un oponente próximo al combate.

Coby conserva el motor cinemático de COBY-001. Sigue sin collider registrado, receptor de daño ni membresía en el turno grupal. El miedo no altera la neutralidad ni la persistencia.

## Importación y apoyo

Los 24 PNG conservan su lienzo de 512 × 384 y usan Sprite Single, 160 PPU, filtro Point, alfa y texturas sin compresión. Idle de Coby mide 214 px a 160 PPU. La referencia Idle de Luffy mide 296 px a 192 PPU. La relación visible es 86,8 %. Walk mide 201–202 px, Look 205–210 px y ScaredCover baja progresivamente de 214 a 143 px por la flexión de las rodillas. Las diferencias se conservan como poses de los dibujos.

El pivote horizontal es 0,5. El vertical se ajusta a la última fila opaca de las suelas, que está en la fila 325 o 326 y en la 323 para ScaredCover_03 y ScaredCover_06. La capa visual se apoya en el origen de los pies, con escala unitaria. Se limpió el halo claro en el alfa de las fuentes y se conservaron los blancos interiores. La auditoría todavía registra píxeles claros en algunos bordes, sobre todo Walk_02–07. Revisa esos fotogramas sobre fondo oscuro en Game View, junto con los detalles de las gafas y de la camisa.

## Archivos

- PNG y metadatos de Assets/_Game/Art/Characters/Coby.
- Prefab CobyObserver y los scripts CobyObserver, NearbyCombat y ObserverPresentation.
- Pruebas CobyAssetTests y casos de Coby en LuffyMovementTests.

## Validación manual

1. Abre PrototypeMovement en Play. Busca a Coby a la derecha del objetivo de entrenamiento. Mira Idle y espera a que recorra el tramo en ambos sentidos. Observa que las suelas pisan la misma línea.
2. Ataca al objetivo desde una distancia segura para Coby. Debe parar, mirar a Luffy y retomar el recorrido. Pasar caminando no debe activar Look.
3. Durante Play, acerca un pirata a menos de 0,85 unidades de su torso, lanza una bala que pase cerca o golpea en su proximidad. Comprueba en Step que pasa de sorpresa a cobertura, mantiene ScaredCover_06 y se incorpora al desaparecer el peligro. Repite con el peligro a cada lado.
4. Cruza su posición con Luffy y prueba que una bala pasa a través de él. Pierde una vida y confirma que no se duplica. Tras el Game Over, pulsa R y verifica la posición inicial.

## Resultados

Unity 6000.6.7f1 ejecutó las suites completas en una copia temporal. Resultado final de **115/115 EditMode y 99/99 PlayMode**, con cero fallos y cero omisiones. Se verificaron los 24 sprites, el apoyo, la prioridad y recuperación de Scared, la pose sostenida, los giros, el paso del proyectil y las regresiones de movimiento y persistencia. En la primera ejecución se corrigieron dos casos de prueba que adelantaban el muestreo de la bala o usaban un muñeco que volvía solo a su posición. Queda pendiente la revisión visual interactiva en Game View.
