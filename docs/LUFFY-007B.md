# LUFFY-007B — PirateGunner

## Integración

`PrototypeMovement` contiene un pistolero con ID `prototype.west-deck.gunner.01`. Aparece en la cubierta oeste en x = −7,80. Se descartó una plataforma adicional al oeste porque interrumpía el recorrido de Luffy al ponerse el sombrero caminando. La prueba de salto usa la plataforma baja original de la cubierta central.

`PirateGunner` deriva de `EncounterPirate` y comparte salud, bando, registro de daño y persistencia con los otros piratas. Usa `SwordsmanMotor` y `SwordsmanJumpPlanner` para caminar con apoyo, comprobar bordes y trazar saltos físicos. Al reposicionarse comprueba actores delante de su collider. Su cuerpo conserva contacto físico con otros actores. El prefab tiene un `Rigidbody2D` dinámico con colisión continua y un collider de 0,66 × 1,60. `GunnerPresentation` controla los clips y el fogonazo separado.

El coordinador existente mantiene un atacante activo y 0,22 s entre turnos. El pistolero pide turno antes de apuntar y lo libera al emitir el proyectil o al cancelar. La recarga conserva su plazo aunque el pistolero reciba daño. Al perder una vida, el encuentro devuelve al pistolero vivo a su anclaje y conserva sus HP. Un pistolero derrotado permanece eliminado. Game Over y R recargan la escena y restauran sus HP iniciales.

## Parámetros

| Parámetro | Inicial |
| --- | ---: |
| Salud máxima | 63,75, el 75 % de 85 |
| Velocidad horizontal | 2,35 unidades/s |
| Radio de detección | 5,5 unidades |
| Distancia de disparo desde la boca del cañón | 5 unidades |
| Tolerancia vertical de disparo | 0,65 unidades |
| Distancia preferida | 2,4 unidades |
| Preparación Aim | 0,50 s |
| Clip Shoot | 0,30 s |
| Salida de la bala | 0,05 s dentro de Shoot |
| Recarga | 1,80 s |
| Daño | 12 HP |
| Velocidad de proyectil | 12 unidades/s |
| Espera tendido y fade | 2 s y 0,50 s |

## Estados y disparos

Idle vuelve a evaluar la detección en cada paso de física. Reposition intenta retirarse al entrar Luffy en distancias cortas o busca una posición con visibilidad. Jump, Fall y Land siguen el Rigidbody2D y la detección de suelo. Aim fija la orientación y comprueba la línea desde la boca del cañón. Shoot emite una bala por acción. Reload mantiene el arma en recarga hasta el siguiente turno. Hit interrumpe el apuntado. El derribo por barrido o AirKick elástico pasa por Knockdown y GetUp si aún tiene vida. Defeated cancela la acción, reproduce Death y emite `DefeatedOnGround` una vez, como punto de integración de recompensas.

`CombatProjectile.Spawn` es la creación compartida con F8. El proyectil conserva el propietario, bando, distancia restante y detección mediante barrido circular. Shift usa la defensa frontal de Luffy y el proyectil existente cambia de propietario y bando al reflejarse. El sistema busca el pirata válido visible más próximo en el sentido de la defensa. El impacto válido consume la bala. Los piratas se ignoran como objetivos mientras la bala siga siendo de su bando. La boca del cañón en `Shoot_03` se midió en (0,46, 0,10) unidades respecto del cuerpo y se refleja en X al girar. El fogonazo dura 0,06 s y tiene su propio SpriteRenderer.

## Animación y recursos

Los 70 PNG de 512 × 384 usan Single, transparencia, filtro Point y **150 PPU**. En Idle la silueta de 245 px ocupa aproximadamente 1,63 unidades. Se mantuvo escala de transform `(1,1,1)` y el centro horizontal de cada lienzo. El pivote vertical de cada dibujo alinea el borde visible con y = −0,80 del cuerpo. Jump y Fall acompañan el desplazamiento físico. El controlador de doce estados selecciona clips a través de `GunnerPresentation`, con bucle en Idle y Walk.

La hoja prototipo tiene cambios de proporción en Hit, Knockdown_01 y GetUp_04–06. GetUp_06 mide unos 321 px visibles de alto frente a 245 px en Idle_01. Conviene redibujar ese tramo con la misma altura y proporción del cuerpo de pie. Land_02–04 incluyen polvo dibujado. Shoot conserva los seis dibujos y desplaza `Shoot_01`, con el arma baja, al final del clip. El fogonazo coincide con `Shoot_03`. La fluidez y lectura visual quedan pendientes de revisión manual.

## Archivos

- `Assets/_Game/Scripts/Enemies/PirateGunner.cs` y `GunnerPresentation.cs`.
- `Assets/_Game/Scripts/Enemies/EncounterPirate.cs` y `SwordsmanEncounter.cs`, para configurar el contacto al integrar un miembro.
- `Assets/_Game/Scripts/Combat/CombatProjectile.cs` y `DefenseTraining.cs`, para compartir la creación de proyectiles.
- `Assets/_Game/Art/Characters/PirateGunner/`, `Animations/PirateGunner/` y `Prefabs/PirateGunner.prefab`.
- `Assets/_Game/Scenes/PrototypeMovement.unity`, instancia al oeste y referencia al coordinador.
- `Assets/_Game/Tests/EditMode/GunnerAssetTests.cs` y `Tests/PlayMode/LuffyMovementTests.cs`.

## Validación manual en Unity

1. Entra en Play en `PrototypeMovement` y avanza hacia la izquierda hasta la cubierta del pistolero. Observa la distancia que intenta mantener y prueba acercarte por ambos lados.
2. Colócate frente al cañón. Comprueba la anticipación, que sale una bala por disparo y que la recarga deja tiempo para contraatacar. Usa Shift de frente y comprueba el retorno de la bala.
3. Para repetir el salto en Game View, pausa Play y coloca al pistolero en (11,60, −0,34), sobre la cubierta central. Coloca a Luffy encima de la plataforma baja cerca de x = 15,00 y reanuda. Tras probar el salto, acércate al pistolero, usa J, K, el barrido y AirKick, y observa caída, recuperación y derrota.
4. Para repetir el rebote a otro pirata de forma controlada, coloca `Training Target` entre Luffy y el pistolero durante Play, en el sentido de la defensa. Comprueba que la bala lo atraviesa al salir y solo lo daña al regresar reflejada.
5. Pierde una vida con el pistolero herido y comprueba sus HP al volver. Derrótalo y vuelve a perder una vida. Tras Game Over, pulsa R y verifica que aparece una sola instancia con 63,75 HP.

## Resultados

Unity 6000.6.7f1 ejecutó las suites completas en una copia temporal. **106/106 EditMode y 84/84 PlayMode**, con cero fallos. EditMode verificó el prefab, los parámetros, los 70 sprites, su escala, el apoyo y la clave de disparo. PlayMode verificó detección bilateral, retroceso, borde, salto, apuntado, posición de salida, un proyectil por disparo, daño, recarga, obstáculos, reflejo hacia el tirador y hacia otro pirata, turnos, derribo, reacciones y desaparición. También pasó el ciclo de vidas y R y las regresiones de Luffy, los espadachines y el corpulento.

La aprobación visual en Game View queda pendiente.

## LUFFY-007B.1 — Alcance, defensa cercana y presentación

La detección se limitaba a 5,50 unidades desde el cuerpo. La distancia de tiro de 5,00 unidades también limitaba el recorrido de la bala. El pistolero podía retroceder si Luffy se acercaba. Al quedar bloqueado, su única acción ofensiva era el arma de fuego. La salud de 63,75 HP provenía del 75 % del espadachín.

| Parámetro | Anterior | Actual |
| --- | ---: | ---: |
| Radio de detección | 5,50 | 9,625 |
| Alcance y recorrido máximo de la bala | 5,00 | 8,75 |
| Velocidad de bala | 12 unidades/s | 12 unidades/s |
| Tiempo máximo de vuelo recto | 0,42 s | 0,73 s |
| Salud máxima | 63,75 HP | 85 HP |
| Apuntado, recarga y daño | 0,50 s, 1,80 s, 12 HP | 0,50 s, 1,80 s, 12 HP |

El tiro exige que el pistolero esté en cámara, con línea de visión desde el cañón. Más allá del alcance de detección anterior, el tirador debe estar entre el 20 % y el 80 % horizontal del visor. Se comprueba durante el apuntado y al disparar. En el tramo cercano se conserva el reposicionamiento alrededor de obstáculos. En el tramo lejano espera si aún queda fuera de la zona visible de anticipación.

### Cuchillo y rebote de Luffy

La lógica de `KnifeAttack` queda preparada con alcance frontal de 1,05 unidades, daño de 7 HP, preparación de 0,25 s y 0,65 s de recuperación tras el clip. La retirada se comprueba primero. El cuchillo usa el turno compartido, la hitbox con impacto único y el bloqueo frontal de arma blanca. La recarga impide entrar al estado. La acción solo se habilita cuando el controlador contiene el clip **y** el estado `KnifeAttack`. El proyecto aún no tiene esos recursos y la acción queda desactivada en juego.

Para crear `KnifeAttack`, dibuja en secuencia guardia corta con la hoja visible, mano que la lleva atrás, anticipación con peso en el pie trasero, extensión frontal en la clave de impacto, retirada de la mano y vuelta a guardia. Mantén 150 PPU, la misma proporción de cabeza y torso de Idle y el apoyo en la línea y = −0,80 del cuerpo.

Luffy ya tenía cuatro dibujos de `GuardBulletImpact` con defensa, compresión, devolución y regreso a guardia. El clip pasa de 0,32 a **0,26 s** y conserva el anclaje fijo del hijo Visual. La bala sigue reflejándose al contacto físico y su ocultación visual usa la nueva duración para encajar con la bala dibujada. `LuffyDefense.BulletReflected` emite una señal por rebote aceptado. El contador existente sigue disparando el clip del Animator. La devolución conserva la dirección, velocidad y consumo de resistencia anteriores.

### Proporciones del pistolero

Los pivotes y márgenes ya alineaban el apoyo y todos los dibujos usan 150 PPU. La diferencia de tamaño está en la silueta: `Idle_01` mide unos 245 px de alto, `Knockdown_01` 312 px y `GetUp_04–06` 279, 293 y 321 px. Se mantiene la escala del prefab. Knockdown comienza ahora en `Knockdown_02` y GetUp conserva la progresión tendido → rodilla → torso, para enlazar a `Idle_01` antes de mostrar los dibujos sobredimensionados. La duración física de derribo y recuperación se conserva.

Quedan pendientes de redibujo `Hit_01–04` por tamaño de cabeza y torso, `Knockdown_01` por altura al entrar, y `GetUp_04–06` por aumento progresivo de escala. `Death_01–03` conserva el cambio de postura de pie a suelo. En Game View hay que revisar la continuidad de pies y hombro antes de aprobar el acabado de Death.

### Archivos y validación

- `PirateGunner.cs`, `GunnerPresentation.cs` y `PirateGunner.prefab` contienen alcance, visibilidad, 85 HP y la integración de cuchillo.
- `AttackDefinition.cs` y `LuffyDefense.cs` contienen la entrega del cuchillo y la señal de rebote. `PrototypeMovement.unity` y `Luffy_GuardBulletImpact.anim` sincronizan la duración visual.
- `Gunner/Knockdown` y `Gunner/GetUp` son los clips ajustados en `Animations/PirateGunner`. Los PNG originales se conservan.

En Game View, avanza al oeste y deja que el pistolero te apunte desde lejos con ambos personajes visibles. Bloquea con Shift y observa la compresión del torso y la devolución. Repite sin Shift y con un obstáculo entre los dos. Acércate al tirador, acorrálalo y comprueba que busca retirada y que el cuchillo queda pendiente de arte. Usa barrido, observa el apoyo de GetUp y comprueba la muerte desde pie y desde suelo.

### Resultados de LUFFY-007B.1

Unity 6000.6.7f1 ejecutó las suites completas en una copia temporal. **106/106 EditMode y 86/86 PlayMode**. Se comprobaron el tiro a 7,9 unidades con anticipación en cámara, la ausencia de disparos cuando el tirador está fuera de vista, la persistencia y el reinicio con 85 HP, el evento exclusivo de rebote aceptado, la posición de Luffy durante la reacción y el bloqueo de KnifeAttack cuando falta arte. Las regresiones de proyectiles, bloqueo, reflejo, turnos, sombrero y otros enemigos también pasaron. Queda pendiente revisar el acabado en Game View. La ejecución del cuchillo con arte final se verificará al integrar su clip y estado.

## LUFFY-007B.2 — Diagnóstico previo

El suelo oeste va de x = −10 a 8. El límite izquierdo de Luffy en x = −9,5 deja un tramo jugable de hasta 17,5 unidades. La detección de 9,625 y el alcance desde el cañón de 8,75 cubrían solo parte de ese tramo. A 12 unidades/s, la bala agotaba ese alcance en unos 0,73 s. Además, por encima de 5,5 unidades, el pistolero debía quedar en el 60 % central de la cámara. Con cámara ortográfica de tamaño 5 y una vista de 16:9 centrada en Luffy, ese margen representa unas 5,33 unidades a cada lado. El encuadre podía descartar al tirador aun con trayectoria despejada. La prueba anterior de 7,9 unidades acercaba la cámara a un punto medio entre ambos actores.

El radio de activación de los espadachines de la cubierta central solo gobierna su persecución. El Gunner comparte la cola pero decide su propia activación. El raycast del arma ya comprueba sólidos, orientación y altura antes de apuntar y durante el tiro. La retirada anterior usaba un único umbral de 2,4 unidades, sin distancia objetivo distinta. Contra un borde o una pared, el planificador de plataformas solo entraba por la altura de Luffy o por falta de tiro, y el tirador podía volver a intentar caminar hacia el jugador.

Los dibujos de Death están a 150 PPU y con pivotes en la línea de apoyo. La silueta crece en el propio dibujo: `Death_03–06` miden aproximadamente 326–340 px de ancho, frente a 210 px del Idle con pistola y 261 px de `Knockdown_04`, que también está tendido. Las proporciones importadas y los pivotes no explican esa diferencia.

### Balance y combate por cubierta

| Parámetro | LUFFY-007B.1 | LUFFY-007B.2 |
| --- | ---: | ---: |
| Detección | 9,625 | 18 unidades |
| Alcance de bala desde el cañón | 8,75 | 17,50 unidades |
| Velocidad de bala | 12 | 12 unidades/s |
| Vuelo máximo sin impacto | 0,73 s | 1,46 s |
| Salud | 85 | 100 HP |
| Apuntado | 0,50 s | 0,45 s |
| Recarga | 1,80 s | 1,50 s |
| Daño de bala | 12 | 12 HP |
| Desnivel de tiro | 0,65 | 1,05 unidades y pendiente máxima de 0,35 |
| Inicio de retirada | 2,40 | 3,00 unidades |
| Distancia objetivo / seguridad | — | 5,00 / 1,60 unidades |

En la instancia de PrototypeMovement, el primer acercamiento a 5,5 unidades activa el encuentro al oeste. Después, la detección y el tiro cubren su tramo jugable de x = −9,5 a x = 8. El anclaje, los límites relativos y la aproximación inicial se pueden configurar para otras zonas. El tirador conserva Aim y la comprobación de obstáculos desde el cañón. Si se encuentra fuera de cámara durante Aim o el inicio de Shoot, aparece un aviso a la izquierda o derecha hasta que sale la bala o se cancela el tiro. Luffy conserva la defensa y el rebote.

Por debajo de 3 unidades, el pistolero intenta recuperar 5. Los dos umbrales evitan alternar entre avance y retirada a cada paso. Comprueba apoyo, bordes, sólidos y actores, y limita la marcha y el aterrizaje a su zona. Si topa con un obstáculo, busca un despegue y un apoyo elevado más lejos de Luffy. Desde arriba puede mantener la posición si el cañón tiene una trayectoria despejada con poca inclinación. Puede retirarse mientras corre el temporizador de recarga. Si queda atrapado, puede apuntar desde 1,6 unidades con visión libre. Más cerca, espera mientras falte el arte de KnifeAttack.

### Muerte y arte pendiente

El clip conserva `Death_01–02` y enlaza con `Knockdown_03` para la pérdida de equilibrio y `Knockdown_04` como pose final de 261 px. Esa pose mantiene el apoyo original, conserva 150 PPU y ocupa unos 73 px menos de ancho que `Death_06`. Si ya está tendido al recibir el golpe letal, la entrada salta al tramo de suelo. Se conservan 2 s de reposo y 0,5 s de fade.

Para el acabado definitivo, redibujar `Death_03` con el torso flexionado y los pies todavía sosteniendo el peso. Redibujar `Death_04` como el primer contacto lateral, con la cabeza y los brazos del tamaño de `Knockdown_04`. Redibujar `Death_05–06` conservando esa longitud de torso y piernas al asentarse. Los PNG originales siguen disponibles.

### Archivos y comprobación manual

- `PirateGunner.cs`, `GunnerPresentation.cs`, `PirateGunner.prefab` y `PrototypeMovement.unity` contienen la configuración del encuentro, la retirada y el aviso.
- `SwordsmanJumpPlanner.cs` permite acotar la zona de aterrizaje del pistolero. Los otros piratas conservan sus llamadas anteriores.
- `Animations/PirateGunner/Death.anim` referencia las poses de transición y reposo. `GunnerAssetTests.cs` y `LuffyMovementTests.cs` verifican la nueva configuración y el comportamiento.

1. En Game View, ve a la cubierta oeste hasta que el pistolero apunte. Retrocede hacia x = 7,4, antes del hueco. El aviso debe aparecer en el borde izquierdo si el tirador sale del visor, antes de que la bala cruce la cubierta. Mira hacia el tirador y usa Shift para comprobar el rebote.
2. Avanza hacia el pistolero hasta que empiece a retirarse. Observa que sigue recuperando distancia pasada la marca de 3 unidades. Llévalo al extremo oeste y comprueba que se detiene en suelo, apunta si tiene espacio suficiente y espera si Luffy está demasiado cerca.
3. Para repetir la alternativa elevada sin modificar el nivel, en una sesión descartable de Play añade una caja estática de 1,8 × 0,23 con centro en (1,38, −0,465). Coloca al pistolero en (−0,42, −0,34) y a Luffy cerca de su punto inicial de x = −1,62. Comprueba que busca un arco junto al obstáculo, aterriza y vuelve a evaluar el tiro. Sal de Play para descartar la caja.
4. Derrótalo de pie y tras un barrido. Compara `Knockdown_04` tendido con Idle, observa el apoyo durante el reposo y verifica el fade.

### Resultados de LUFFY-007B.2

Unity 6000.6.7f1 ejecutó las suites completas en una copia temporal. **106/106 EditMode y 88/88 PlayMode**, con cero fallos. PlayMode comprobó el tiro entre actores separados 15,2 unidades, el aviso direccional fuera del visor, el agotamiento de la bala a 17,5 unidades, la retirada y el tiro desde una plataforma elevada. Pasaron las regresiones de obstáculos, bordes, reflejo, fuego amigo, turnos, impactos únicos, persistencia y R con 100 HP. EditMode verificó los parámetros y el ancho, escala y apoyo de la pose final de muerte. Queda pendiente la validación visual en Game View.

## LUFFY-007B.3 — Contacto entre Luffy y el pistolero

El pistolero, el espadachín y el corpulento usan un `Rigidbody2D` dinámico de colisión continua y un `BoxCollider2D` sólido en la capa 0. La matriz de colisión de Unity permite el contacto en esa capa. En el espadachín y el corpulento, `SwordsmanMotor.IgnoreActor` exceptúa el par entre su cuerpo y los colliders de Luffy. El pistolero omitía esa llamada. Por eso el solucionador de contactos podía desplazar su cuerpo cuando Luffy caminaba contra él. Su retirada era una acción independiente de la IA, aplicada mediante la velocidad del motor.

`PirateGunner.cs` reutiliza ahora esa excepción al localizar a Luffy. La consulta de actores para caminar ignora también a Luffy y conserva su comprobación de otros piratas. Las consultas de hitbox y el barrido de proyectiles siguen encontrando el collider. La retirada y el empuje de un impacto válido siguen aplicándose mediante el motor. La física con la cubierta y las plataformas conserva el collider sólido y el mismo par de colisión.

`GunnerAssetTests.cs` comprueba el cuerpo dinámico y el collider sólido. `LuffyMovementTests.cs` aísla el contacto del movimiento de la IA y verifica también daño de J y desplazamiento por un impacto válido. El balance continúa en 100 HP, alcance 17,5, preparación 0,45 s, recarga 1,50 s y daño de bala 12. El cuchillo permanece desactivado.

### Validación manual

1. En `PrototypeMovement`, activa el encuentro al oeste. Acorrala al pistolero en un tramo plano y mantén la dirección de marcha con Luffy hasta quedar al otro lado. Repite desde la dirección opuesta. Observa que el contacto de marcha no desplaza al pistolero, aunque su IA puede girar o retirarse por su cuenta.
2. Acércate con J y K y remata con un golpe que provoque empuje o barrido. Comprueba que el daño y el retroceso de combate se distinguen de la marcha. Observa que vuelve a quedar apoyado y puede levantarse.
3. Aléjate, deja que apunte y refleja una bala de frente con Shift. Repite una retirada cerca de un borde o de una plataforma.

### Resultados de LUFFY-007B.3

Unity 6000.6.7f1 ejecutó las suites completas en una copia temporal. **107/107 EditMode y 90/90 PlayMode**, con cero fallos. Las nuevas pruebas confirmaron que Luffy cruza al pistolero sin desplazarlo, que J conserva su daño y que un impacto válido sí mueve al cuerpo manteniendo el apoyo. Pasaron las regresiones de retirada, plataformas, proyectiles, reflejo, otros piratas, persistencia y tres vidas. La comprobación interactiva en Game View queda pendiente.

## LUFFY-007B.4 — Corrección visual del PirateGunner

La revisión de los 70 PNG y 12 clips encontró píxeles blancos opacos y semitransparentes en el borde de las siluetas. El filtro Point y las texturas sin compresión ya estaban configurados. Las diferencias de proporción pertenecen a los dibujos. Idle y Walk miden unos 245 px de alto, mientras que Hit_01–04 llegan a 293 px. GetUp_01 alcanza 424 px de ancho y Death_03–06 miden entre 326 y 340 px. En Land_02 y Land_03 el pivote seguía el polvo que sobresale por debajo de las botas.

- `Editor/GunnerSpriteImporter.cs` limpia, durante la importación, el borde claro neutro que queda entre el fondo transparente y un contorno oscuro. La regla conserva los blancos interiores y el polvo de color. Los PNG fuente siguen intactos.
- `Hit.anim` reutiliza la reacción de Death_01, la flexión de Death_02 y la postura Idle_01. `Knockdown.anim` usa las poses 02, 03 y 04. `GetUp.anim` parte de la misma pose tendida 04, pasa por 03 y 02, y termina en Idle_01. Death comparte la pose tendida 04 y conserva su reposo de 2 s y su desvanecimiento de 0,5 s.
- Los clips Hit, Knockdown y GetUp conservan sus duraciones de 0,24 s, 0,38 s y 0,45 s. `GunnerPresentation.cs` acompasa el final de la pose tendida con el cambio de fotograma en GetUp a los 0,10 s.
- Los metadatos de Land_02 y Land_03 fijan el pivote vertical en 0,4921875 a partir de la suela opaca. Se conservan 150 PPU, escala unitaria y la configuración física.
- `GunnerAssetTests.cs` verifica la limpieza de borde, la secuencia de sprites y el apoyo. `LuffyMovementTests.cs` comprueba la escala y el apoyo en movimiento, apuntado, impacto, derribo y recuperación.

### Arte pendiente

Para volver a usar los dibujos propios de reacción, redibujar Hit_01–04 con el volumen de cabeza y torso de Idle. Revisar Knockdown_01 por altura y Knockdown_05–06 por ancho. En GetUp_01–06 hacen falta poses intermedias de apoyo de manos, incorporación y vuelta a guardia. Priorizar GetUp_01 por ancho, GetUp_02–03 por las proporciones de la cabeza y GetUp_04–06 por altura. Ajustar Death_03–06 al volumen de Knockdown_04 y mantener la misma línea de apoyo en toda la caída.

### Validación en Game View

1. En `PrototypeMovement`, activa el encuentro del oeste y observa al pistolero en ambos sentidos sobre un fondo oscuro. Revisa el contorno, los blancos del chaleco y del arma, y el apoyo de las botas al caminar, apuntar, disparar y recargar.
2. Provoca una retirada con salto y observa el aterrizaje cuadro a cuadro. Comprueba que las botas apoyan en la superficie aunque el polvo se extienda debajo.
3. Golpéalo con J o K y usa un barrido. Comprueba que la pose tendida al final del derribo coincide con el inicio de GetUp y que la recuperación vuelve a guardia sin desplazamiento aparente.
4. Derrótalo de pie y tras un derribo. Observa la caída, los 2 s de reposo y los 0,5 s de desvanecimiento. La aprobación visual queda pendiente de esta revisión interactiva.

### Referencia de apoyo por clip

Idle, Walk, Aim, Shoot y Reload conservan la línea de apoyo común de los dibujos. Hit, Knockdown, GetUp y Death usan poses con pivotes compatibles y comparten la referencia de la cubierta. Jump y Fall conservan los pivotes de los dibujos y acompañan al Rigidbody2D. Land distingue el apoyo de la bota de las partículas de polvo. El material iluminado de sprites coincide con el usado por los otros piratas. Se conservó la densidad propia de cada personaje.

### Resultados de LUFFY-007B.4

Unity 6000.6.7f1 ejecutó las suites completas en una copia temporal. **108/108 EditMode y 91/91 PlayMode**, con cero fallos y cero pruebas omitidas. Unity importó los 70 PNG del pistolero. Pasaron las comprobaciones de escala, pivotes y fotogramas, la transición de Walk a Aim y la continuidad de Hit, Knockdown y GetUp. También pasaron las regresiones de derrota, contacto lateral, daño y retroceso, disparo y reflejo, persistencia y reinicio.

## LUFFY-007B.5 — Referencia visual del PirateSwordsman

| Configuración | PirateSwordsman | PirateGunner |
| --- | --- | --- |
| Texturas | 206 PPU, Bilinear, sin compresión en Default, perfiles Standalone y Android sin override | 150 PPU, Point, sin compresión en Default ni en los perfiles del recurso |
| Transparencia y geometría | Alfa como transparencia, malla Tight, pivote personalizado. Idle_01 tiene pivote (0,5, 0,36138391) | Mismo criterio. Idle_01 conserva el pivote (0,5, 0,46354167) |
| Renderer y Animator | SpriteRenderer en la raíz, escala 1, mismo material Sprite-Lit, orden 0, sin root motion, cambio de clip por código | Misma estructura. Controlador con 12 clips y sin transiciones automáticas |
| Apoyo y física | BoxCollider2D sólido de 0,72 × 1,65, offset vertical 0,15072814, base local −0,67427186 | BoxCollider2D sólido de 0,66 × 1,60, offset cero, base local −0,80 |
| Reacciones y muerte | Hit, Knockback, Knockdown y GetUp son clips dedicados. Defeated reutiliza Knockdown | Hit, Knockdown, GetUp y Death son estados separados. Death conserva el encadenado hasta la misma pose tendida que Knockdown |

Ambos orientan el SpriteRenderer con flipX y no usan offsets de Transform para compensar sus dibujos. Ambos cuerpos usan gravedad 2, interpolación y colisión continua. Se conserva el PPU de cada hoja y el filtro Point del pistolero porque sus dibujos tienen otra resolución. Igualar los PPU o copiar el pivote numérico del espadachín cambiaría el tamaño o la altura del pistolero.

El borde del pistolero ya era visible en los PNG. Con el mismo umbral de gris claro opaco junto a píxeles transparentes, Idle_01 del espadachín daba 0 píxeles y Aim_06 del pistolero daba 411. El importador de 007B.4 dejaba pasar contornos opacos con más de una fila. La limpieza se incorporó directamente al alfa de los 70 PNG del pistolero. Se eliminó el postprocesador de 007B.4 y su referencia en las pruebas. Aim_06 pasó de 411 a 4 píxeles bajo ese criterio y conserva 187 píxeles claros opacos interiores. En la vista de los PNG sobre fondo oscuro aún se aprecian puntos claros aislados en Knockdown_04 y alrededor del polvo de Land. Conviene comprobarlos en Game View junto con los brillos del arma y del chaleco.

La limpieza cambió la última fila opaca de varios dibujos. Se recalcularon los pivotes afectados contra la base local del collider (−0,80), usando el apoyo opaco y dejando fuera el polvo semitransparente. Idle, Walk, Aim, Shoot y Reload conservan la misma referencia local. Hit, Knockdown, GetUp y Death comparten esa referencia, incluida la pose tendida. Jump y Fall conservan sus pivotes y acompañan al Rigidbody2D. Land se comprueba con el apoyo opaco del dibujo. Se conservaron los clips y sus tiempos.

Para reducir el salto de volumen, se corrigieron uniformemente en los propios PNG Death_01 y Death_02 al 96 %, y Knockdown_03 y Knockdown_04 al 94 %, con centro horizontal y línea de apoyo fijos. Knockdown_04 pasó de 261 a 245 px de ancho y sigue siendo la pose final de Death. Se conservan el reposo de 2 s y los 0,5 s de desvanecimiento. Los dibujos Hit_01–04, Knockdown_01/05/06, GetUp_01–06 y Death_03–06 siguen fuera de las secuencias y requieren redibujo para recuperar sus poses propias. Los dibujos usan el mismo tamaño de lienzo, PPU y escala de GameObject.

En las referencias opacas del espadachín, Idle_01 mide 333 px de alto y Hit_01 mide 327 px, una reducción cercana al 2 %. En el pistolero, Idle_01 mide 245 px y la reacción inicial seleccionada, Death_01, queda en 241 px tras ajustar el dibujo. Como referencia de proporción, el GetUp inicial del espadachín mide 454 px de ancho frente a sus 333 px de altura en Idle. La pose tendida del pistolero mide 245 px de ancho frente a 245 px de altura de pie. Estas medidas incluyen accesorios visibles.

Archivos modificados en esta etapa. PNG y pivotes afectados bajo Art/Characters/PirateGunner, retirada del importador y ensamblado Editor de 007B.4, GunnerAssetTests.cs, Game.Tests.EditMode.asmdef, LuffyMovementTests.cs y esta guía.

### Validación en Game View

1. Abre PrototypeMovement, entra en Play y activa el encuentro del oeste. Compara en Game View el contorno del pistolero y del espadachín sobre el fondo oscuro, en ambos sentidos. Mira el borde de la cabeza, las botas, los blancos interiores del chaleco y los brillos del arma.
2. Mantén al pistolero en la cubierta y alterna acercamiento y distancia para observar Idle, Walk, Aim, Shoot y Reload. Pausa y avanza fotograma a fotograma con Step. Compara las suelas con la línea de cubierta, especialmente al cambiar de estado.
3. Provoca una retirada con salto y comprueba Jump, Fall y Land en una plataforma. Distingue las botas del polvo en Game View.
4. Usa J o K, provoca un barrido y revisa Hit, Knockdown y GetUp. Reduce la velocidad de reproducción para comparar cabeza y torso con Idle. El primer fotograma de GetUp parte de la misma pose tendida.
5. Derrótalo de pie y tras un derribo. Verifica el apoyo del cuerpo, el reposo y el desvanecimiento. La aprobación visual queda pendiente de esta revisión.

### Resultados de LUFFY-007B.5

Unity 6000.6.7f1 ejecutó las suites completas con los PNG y pivotes finales en la copia temporal con dependencias verificadas. **108/108 EditMode y 91/91 PlayMode**, con cero fallos y cero omisiones. Se comprobaron material, configuración de importación, contorno de Aim_06, PPU, apoyo, proporción de la pose tendida y continuidad hasta Death. Pasaron las regresiones de combate, proyectiles, reflejo, retirada, persistencia y reinicio.

## LUFFY-007B.6 — KnifeAttack

La auditoría encontró que PirateGunner ya tenía una definición del ataque y una rama de IA para usarla cuando falla la retirada. La rama exigía un estado KnifeAttack del Animator que no existía. AttackHitbox ya filtraba el equipo y registraba un máximo de un impacto por receptor y por ataque. LuffyDefense ya trataba HitDelivery.Knife como un corte para la guardia frontal con Shift. El encuentro ya podía reservar y liberar el turno compartido.

La retirada a pie y la búsqueda de una salida elevada se evalúan primero. Si ambas fallan y Luffy está delante, a la altura del pistolero, a 1,20 unidades o menos y con línea de visión, el pistolero puede pedir el turno. El corte inflige 7 HP sin defensa, comienza a los 0,25 s y termina a los 0,34 s. La recuperación dura 0,65 s. El turno se conserva durante la secuencia de 0,99 s y se libera al terminar o al interrumpirse por daño, derribo o derrota. El pistolero vuelve a evaluar la retirada y el disparo. Si aún había una recarga en curso, se conserva su plazo. El corte usa las reglas existentes para el daño de espada contra la guardia de Luffy.

GunnerPresentation genera dos SpriteRenderer hijos a partir de los sprites referenciados en PirateGunner.prefab. La pose base del cuerpo se mantiene fija en el primer fotograma de Idle. La capa del cuchillo se mueve desde una posición de agarre al alzar, cortar y recoger el arma. La capa de corte se enciende en el mismo paso de física que habilita la consulta de daño. Ambas se reflejan hacia el lado del ataque y se ocultan al salir del estado. Los metadatos de Knife.png y KnifeSlash.png usan filtro Point, alfa y texturas sin compresión. Se conservan sus PNG, incluido el brillo claro propio del efecto.

Archivos de esta etapa. PirateGunner.cs, GunnerPresentation.cs, PirateGunner.prefab, los dos metadatos de texturas en KnifeAttack, GunnerAssetTests.cs, LuffyMovementTests.cs y esta guía.

La mano del cuerpo conserva la pose de Idle. El recorrido del cuchillo y del arco es de prototipo y queda pendiente comprobar el agarre y la escala en ambas orientaciones. No requiere modificar el Transform, el collider ni las animaciones existentes del cuerpo.

### Validación en Game View

1. Abre PrototypeMovement y activa el encuentro del oeste. Acércate con espacio detrás del pistolero y verifica que se retire.
2. Acorrálalo contra un obstáculo alto que le impida caminar y saltar. Quédate delante, a menos de 1,20 unidades, y observa la preparación, el arco y la recuperación. Un corte sin defensa debe infligir 7 HP una sola vez. Repite desde el otro lado para revisar el agarre y el reflejo del arma.
3. Repite sosteniendo Shift de frente. Comprueba la guardia y el consumo de resistencia. Provoca un derribo durante el gesto y verifica que el arma y el arco desaparecen al interrumpirse.
4. Deja espacio tras un corte. Comprueba que recupera distancia, vuelve a apuntar y sigue disparando y recargando. Con otros piratas presentes, observa que respetan el turno compartido.

### Resultados de LUFFY-007B.6

Unity 6000.6.7f1 ejecutó las suites completas en la copia temporal. **109/109 EditMode y 93/93 PlayMode**, con cero fallos y cero omisiones. Pasaron las pruebas de retirada prioritaria, exclusión por alcance, sincronización del efecto y la hitbox, daño único de 7 HP, guardia frontal, orientación, recuperación de 0,65 s, liberación del turno, cancelación por derribo y derrota, y retorno al disparo. También pasaron las regresiones de proyectiles, reflejo, navegación, colisiones laterales, tres vidas y persistencia.

## LUFFY-007B.7 — GunBash

El pistolero sustituye el cuchillo por un golpe con su arma. GunBash.anim y PirateGunner.controller usan, en orden, los cinco dibujos completos GunBash_01–05. El SpriteRenderer del cuerpo conserva el volteo habitual. Se retiraron la creación de las dos capas visuales del cuchillo y sus referencias del prefab. Los sprites del cuchillo se conservan en el proyecto.

Los cinco PNG son de 512 × 384. Se importan a 150 PPU, con filtro Point, alfa y sin compresión. El pivote horizontal permanece centrado y el apoyo local se mantiene en −0,80 unidades, a la altura de la base del collider. El tercer fotograma tiene la última fila opaca un píxel más arriba, por lo que su pivote vertical sube un píxel dentro de la imagen. Las siluetas opacas miden de 245 a 246 px de alto. La anchura del cuarto dibujo aumenta al extender el arma. El clip anima únicamente la referencia del sprite, sin curvas de posición ni escala.

Los primeros tres fotogramas van de 0 a 0,25 s. GunBash_04 se muestra de 0,25 a 0,34 s y coincide con la ventana de la hitbox. GunBash_05 cubre los 0,65 s de recuperación. La presentación muestrea el clip en el mismo paso de física que usa la hitbox. Se conservan el alcance frontal de 1,20 unidades, los 7 HP, el impacto único, la guardia con Shift, la prioridad de retirada y los turnos. Los datos serializados del ataque anterior se migran a los campos GunBash. El golpe sigue entrando por la misma regla de guardia de Luffy. El derribo o la derrota lo cancelan y liberan el turno.

Archivos de esta etapa. Metadatos de GunBash y sus cinco sprites, GunBash.anim y su meta, PirateGunner.controller, PirateGunner.prefab, GunnerPresentation.cs, PirateGunner.cs, GunnerAssetTests.cs, LuffyMovementTests.cs y esta guía.

### Validación en Game View

1. En PrototypeMovement, entra en Play y activa el encuentro del oeste. Si hay espacio detrás del pistolero, verifica que dé prioridad a retirarse.
2. Acorrálalo contra una pared demasiado alta para saltarla y sitúa a Luffy a menos de 1,20 unidades. Pausa y usa Step para ver los cinco dibujos. Repite a la izquierda y a la derecha. Observa que el arma sea parte del dibujo, que las botas apoyen y que el torso mantenga su tamaño.
3. Comprueba que Luffy recibe un único golpe en GunBash_04. Repite sosteniendo Shift de frente y luego derriba al pistolero durante la preparación.
4. Dale espacio durante la recuperación. Confirma que vuelve a apuntar, disparar y recargar.

### Resultados de LUFFY-007B.7

Unity 6000.6.7f1 ejecutó las suites completas en la copia temporal. **110/110 EditMode y 94/94 PlayMode**, con cero fallos y cero omisiones. Las pruebas comprobaron los cinco fotogramas, PPU, apoyo, altura, orientación en ambos sentidos, daño único en GunBash_04, guardia, retirada prioritaria, cancelación, retorno al disparo y regresiones de combate y persistencia. La revisión de las transiciones y del apoyo en Game View queda pendiente.

### Limpieza del KnifeAttack anterior

Antes de retirar los recursos, GunBash ya había pasado 110 pruebas EditMode y 94 PlayMode. Se buscaron los cuatro GUID de KnifeAttack en Assets, ProjectSettings y Packages y se comprobó con AssetDatabase.GetDependencies que ningún activo externo referenciaba la carpeta ni sus archivos. Se verificó la retirada mediante AssetDatabase.DeleteAsset en la copia temporal. En el proyecto local se retiraron los mismos elementos, incluida la meta de la carpeta, enviándolos a la Papelera de Windows.

- Bajo Art/Characters/PirateGunner/KnifeAttack se retiraron Knife.png, KnifeSlash.png y LEEME.txt con sus tres archivos .meta. También se retiraron la carpeta KnifeAttack y KnifeAttack.meta.
- Los SpriteRenderer hijos del cuchillo y del arco habían sido reemplazados por el renderizador principal y el clip GunBash en 007B.7. Esta limpieza conserva el clip, el estado del Animator y el prefab del pistolero.
- PirateGunner usa la entrega de daño Sword, que pasa por la misma regla de guardia frontal que usaba el cuchillo. Se retiraron la etiqueta Knife de AttackDefinition y su rama redundante de LuffyDefense. Los nombres antiguos en FormerlySerializedAs conservan la migración de campos ajustados previamente. Las pruebas que buscan los nombres de los hijos antiguos comprueban su ausencia y no cargan sus recursos.

Tras la limpieza, Unity 6000.6.7f1 volvió a ejecutar las suites completas. **110/110 EditMode y 94/94 PlayMode**, con cero fallos y cero omisiones. Las pruebas confirmaron GunBash en ambas orientaciones, el bloqueo frontal y las regresiones de combate y persistencia.

### Validación de publicación GIT-002

La funcionalidad del PirateGunner fue aprobada manualmente en Unity según la validación del proyecto. Para esta publicación se ejecutaron nuevamente las suites completas en Unity 6000.6.7f1. Pasaron **110/110 EditMode y 94/94 PlayMode**, con cero fallos y cero omisiones. Queda margen de mejora en algunas poses y transiciones del pistolero.
