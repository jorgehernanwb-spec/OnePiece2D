# LEVEL-010 — Música y efectos de sonido

Implementado en Unity 6000.6.7f1 sobre GIT-028, `01e5c2d2a46b85c909308b6964bf8ef4f7474853`, en `feature/alvida-boss`. La auditoría encontró un `AudioListener` en cada cubierta y un directorio de audio vacío. La arena incorpora un listener en su cámara existente. Las referencias de GIT-028 fueron 160/160 EditMode, 164/164 PlayMode sin gráficos y 164/164 PlayMode con D3D11. [LEVEL-009](LEVEL-009.md)

## Arquitectura

`ShipAudio` se activa al cargar una escena de campaña. Una sola instancia persistente utiliza dos fuentes de música para el fundido, una para el ambiente, una para efectos y una para interfaz. El tema de aventura conserva la misma fuente y el mismo clip entre las cuatro cubiertas. La entrada a AlvidaArena realiza un fundido al tema de jefe. Las fases de Alvida comparten ese tema. Bodegas usa un ambiente amortiguado. Los demás tramos usan oleaje, viento y crujidos suaves.

Los niveles iniciales son 0,26 para música, 0,22 para ambiente, 0,15 para efectos y 0,09 para interfaz. Los pasos tienen una reducción adicional. Los fundidos usan tiempo sin escala. `SetVolumes` expone volumen general, música, efectos y silencio para conectar la interfaz en una etapa posterior. Cada efecto requiere su propio clip válido. La ausencia de un clip omite su reproducción y el juego continúa.

El controlador se conecta a ataques y especiales aceptados, bloqueos, derrota de Alvida y carga de escenas. Los contactos de las hitboxes reproducen impacto solo si el receptor confirma una reducción de HP o el blanco registra daño. El audio del jugador herido y la guardia se emiten después de resolver su defensa. Las fuentes de sonido no participan en las decisiones de combate ni en las cargas de escena.

## Recursos y cobertura

Los **31 WAV** de `Assets/_Game/Resources/ShipAudio/` son síntesis original para este proyecto, generada localmente con Node.js, en mono PCM de 16 bits y 22.050 Hz. No se incorporaron grabaciones ni música de terceros. Los cuatro bucles usan importación comprimida de Unity y los efectos breves usan PCM. El repositorio conserva los WAV y sus metadatos. [Generador local](../Logs/LEVEL-010/generate-audio.cjs)

| Área | Sonidos conectados |
| --- | --- |
| Navegación | Pasos con apoyo e intención de movimiento, salto, aterrizaje y aterrizaje fuerte según velocidad de caída. |
| Combate | Puñetazo y patada de inicio, impacto confirmado, guardia, reflejo de bala y daño a Luffy. Los enemigos comunes tienen espada, disparo al emitir el proyectil, golpe de puño o culata, impacto y derrota asentada. |
| Pistol | Activación, extensión e impacto confirmado de la hitbox. |
| Gatling | Una ráfaga corta de sonido por entrada a Windup y contacto solo en hitbox válida. Se conservan las ocho ventanas y los 5 HP por golpe. |
| Bazooka | Preparación, extensión e impacto contundente cuando se aplica daño. Un ataque fallido conserva su telegraph y su extensión, sin efecto de contacto. |
| Alvida | Tema de combate, sonidos de Sweep, Smash e Impact al entrar en la fase activa, y efecto de contacto confirmado al recibir daño. `Defeated` baja la música y programa una sola señal de victoria después del remate. |
| Interfaz y recorrido | Aparición y cambio de línea de diálogo, apertura de salida, E aceptada y recogida de la ficha existente. La lectura conserva los 3,2 segundos de LEVEL-007. |
| Reinicios | Victoria y Game Over reducen las capas de música y ambiente. Enter y R comienzan una nueva sesión, cortan los efectos pendientes y reinician la música de aventura. |

La campaña tiene fichas de recogida. Las cajas y barriles de bodegas son decoración. Carne, joyas y explosiones aún carecen de un evento jugable en el recorrido. La energía se recupera de forma continua. Mantenerla en silencio evita un efecto repetitivo. El contacto de un proyectil reflejado conserva el efecto de guardia al rebotar.

## Evidencia y verificación

Las pruebas focalizadas comprueban un gestor y un listener, la persistencia del tema de aventura, los cambios de música y ambiente, un Bazooka fallido y un contacto inválido sin sonido de impacto, el impacto válido y la victoria única, los recursos y el reinicio después de Game Over. [Pruebas focalizadas](../Logs/LEVEL-010/tests/Focused.xml)

| Pruebas | Resultado |
| --- | ---: |
| Audio focalizado | [2/2](../Logs/LEVEL-010/tests/Focused.xml) |
| EditMode completo | [160/160](../Logs/LEVEL-010/tests/EditMode.xml) |
| PlayMode completo sin gráficos | [166/166](../Logs/LEVEL-010/tests/PlayMode.xml) |
| PlayMode completo con D3D11 | [166/166](../Logs/LEVEL-010/tests/PlayMode-D3D11.xml) |

Los recorridos con teclado simulado y cámara se ejecutaron con Unity D3D11 y audio habilitado. La sonda registró las señales emitidas y grabó señales PCM de la mezcla de Unity desde el listener. Una grabación digital no sustituye la escucha con auriculares o parlantes. Para comprobar el balance en el equipo de entrega, iniciar `PrototypeMovement`, comprobar que E conserva la melodía, comparar el ambiente de bodegas con proa y verificar que un Bazooka fallido emite extensión sin impacto. En la arena comprobar el cambio de tema, la señal única de victoria y el retorno a aventura con Enter. En otra partida validar Game Over y R. [Ruta de victoria](../Logs/LEVEL-010/victory/Journey.xml) · [Ruta negativa](../Logs/LEVEL-010/negative/Journey.xml)

Los dos recorridos aprobaron y los registros de mezcla corroboraron cuatro aperturas, cuatro salidas, la señal única de victoria tras el remate, una sola señal de Game Over y los reinicios. Las 14 muestras de la repetición tuvieron un pico máximo de −9,3 dBFS y cero muestras recortadas. El fragmento de Game Over termina cuando la sonda pulsa R. [Cubierta inicial](../Logs/LEVEL-010/victory-mezcla/01-PrototypeMovement.wav) · [Bodegas](../Logs/LEVEL-010/victory-mezcla/03-PrototypeCargoDeck.wav) · [Tema de Alvida](../Logs/LEVEL-010/victory-mezcla/05-AlvidaArena.wav) · [Remate y victoria](../Logs/LEVEL-010/victory-mezcla/remate-y-victoria.wav) · [Game Over](../Logs/LEVEL-010/negative-mezcla/game-over.wav) · [Niveles de las tomas](../Logs/LEVEL-010/mezcla-niveles.tsv)

Se verificó también la selección de los ambientes en una prueba a velocidad normal, con cerca de cinco segundos de grabación continua por cubierta. [Exterior](../Logs/LEVEL-010/ambientes/01-PrototypeForwardDeck.wav) · [Interior de bodegas](../Logs/LEVEL-010/ambientes/02-PrototypeCargoDeck.wav) · [Resultado](../Logs/LEVEL-010/ambientes/Journey.xml)

Los hashes SHA-256 de los 83 archivos de `Assets/` de LEVEL-010 coinciden con ambas copias temporales usadas para las pruebas. [Manifiesto SHA-256](../Logs/LEVEL-010/SHA256.txt)

## Archivos y estado de Git

Se añadió `ShipAudio`, una prueba PlayMode y los recursos bajo `Assets/_Game/Resources/ShipAudio/`. Las conexiones de audio se incorporaron al motor de Luffy, hitbox, defensa, estados de los piratas y Alvida, diálogos, salida y recogida de fichas. `AlvidaArena.unity` añade el listener de la cámara. Los cambios quedan locales en `feature/alvida-boss`. Se preservan la modificación ajena de `AlvidaCombatPreview.unity`, `organizationId` y el stash de Coby `94cc8cd`.
