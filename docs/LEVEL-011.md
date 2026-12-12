# LEVEL-011 — Menú principal, pausa y configuración

Proyecto One Piece 2D — El barco de Alvida, Unity 6000.6.7f1. Trabajo local en `feature/alvida-boss` desde GIT-029, `6114471`. Entrega del lunes 14 de diciembre de 2026.

## Menús

`ShipMainMenu` abre el ejecutable y encabeza las escenas habilitadas del build. Jugar carga `PrototypeMovement` con una sesión nueva. Controles y Configuración se abren dentro del menú. Salir cierra el ejecutable de Windows mediante `Application.Quit`.

El menú usa el fondo de la cubierta inicial, sus velas y el mar pixel art. Los paneles azul oscuro y cobre usan los títulos **ONE PIECE 2D** y **EL BARCO DE ALVIDA**. Los botones responden a la selección, al puntero y a la confirmación con el efecto de interfaz existente. La música Adventure y el ambiente OpenDeck vienen de LEVEL-010. Todo el arte y el audio proceden del proyecto. [LEVEL-010](LEVEL-010.md)

Escape durante una partida abre Continuar, Controles, Configuración, Reiniciar partida y Volver al menú principal. Escape cierra la página secundaria o reanuda desde la lista de pausa. Los menús admiten clic y navegación con flechas y Enter. En Configuración, ← y → cambian el valor seleccionado.

## Controles de la campaña

| Acción | Teclas o botón |
| --- | --- |
| Moverse | A/D, ←/→ |
| Saltar | Espacio |
| Agacharse | S, ↓, C |
| Puñetazo | J, clic izquierdo, Enter |
| Patada | K |
| Guardia | Shift izquierdo o derecho |
| Pistol, Gatling, Bazooka | L, I, U |
| Salida de cubierta | E, cuando la salida está abierta |
| Avanzar diálogo | F o avance automático cada 3,2 segundos |
| Pausa | Escape |
| Reiniciar después de Game Over | R |
| Volver a empezar después de victoria | Enter |
| Entrenamiento de defensa en la cubierta inicial | F6 puño, F7 espada, F8 disparo |

El mapa de entrada también admite stick izquierdo, botón sur, este y oeste del mando para movimiento, salto, agacharse y puñetazo respectivamente. Las cuatro puertas y las conversaciones usan teclado.

## Arquitectura

`ShipMenus` se agrega al `PrototypeRun` de cada escena jugable al cargarla. Congela el reloj escalado durante la pausa. Así conserva físicas, animaciones, IA, HP, vidas, progreso, energía y ventanas de combate. La interfaz sigue procesando entrada. Las acciones de combate, salto, diálogo, salida y entrenamiento se filtran mientras la pausa está abierta. El flujo de pausa solo se abre dentro de la fase jugable y antes de la derrota de Alvida.

Continuar recupera la escala previa. Reiniciar carga la primera cubierta sin traspaso de estado, incluso desde cubiertas posteriores. Volver al menú descarga la partida. El tiempo se restaura al descargar la escena. Los reinicios normales de victoria y Game Over siguen por Enter y R.

La instancia persistente de `ShipAudio` sirve al menú y a las cinco escenas jugables. La escena inicial se inicializa también después de cargar, como comprobación de arranque en Windows. La pausa atenúa música y ambiente al 40 %, congela la fuente de efectos y deja activa la interfaz. `SetVolumes` aplica al instante volumen general, música, efectos y silencio, con el ambiente y la interfaz en el canal de efectos. Los cuatro valores se guardan en `PlayerPrefs` bajo `ShipAudio.*`. Restaurar fija los tres volúmenes al 100 % y desactiva el silencio.

## Validación y evidencias

Las pruebas nuevas cubren el primer índice del build, Jugar, pausa y reanudación, conservación de estado, bloqueo de entrada, persistencia de volumen, reinicio, vuelta al menú, gestor y listener únicos, victoria y Game Over. El test de orden conserva la comprobación de las cinco escenas jugables.

| Validación | Resultado |
| --- | --- |
| EditMode completo | [160/160](../Logs/LEVEL-011/tests/EditMode.xml) |
| PlayMode completo sin gráficos | [171/171](../Logs/LEVEL-011/tests/PlayMode.xml) |
| PlayMode completo con D3D11 | [171/171](../Logs/LEVEL-011/tests/PlayMode-D3D11.xml) |
| Pruebas nuevas de menús incluidas en ambas corridas PlayMode | 5/5 en cada una |
| Ruta de victoria | [1/1](../Logs/LEVEL-011/victory/Journey.xml) |
| Ruta de Game Over y reinicio con R | [1/1](../Logs/LEVEL-011/negative/Journey.xml) |
| Avance automático de diálogo a velocidad normal | [1/1](../Logs/LEVEL-011/readability/Journey.xml) |
| Persistencia con cierre y nueva ejecución de Windows | [95 % general, 90 % música, 85 % efectos y silencio activo](../Logs/LEVEL-011/persistencia/persistencia.txt) |

La ruta de Game Over llegó a la arena desde Jugar, agotó las vidas y verificó que Escape mantuviera la pantalla final de derrota. R devolvió a la cubierta inicial con 100 HP, tres vidas, 100 PE y progreso nuevo. La prueba de lectura midió 3,20 segundos para la segunda línea de Coby. [Registro de Game Over](../Logs/LEVEL-011/negative/recorrido-teclado.txt) · [Registro de lectura](../Logs/LEVEL-011/readability/recorrido-teclado.txt)

La primera compilación de Windows expuso un fallo de inicialización de audio al arrancar en la escena nueva. Se corrigió el arranque y se comprobó en el ejecutable que inicia con una instancia de audio y un menú. La comprobación anterior que exigía la cubierta inicial en el índice 0 se actualizó para validar el índice 1. [Arranque Windows](../Logs/LEVEL-011/capturas/Windows-visible.log)

La ejecución final no dejó fallos funcionales en las validaciones de LEVEL-011. Unity emitió un aviso de limpieza de `ComputeBuffer` durante el cierre normal del ejecutable, con código de salida 0. [Registro de Windows](../Logs/LEVEL-011/capturas/Windows-visible.log)

### Recorrido hasta la victoria

La sonda cargó el primer menú y pulsó Jugar. En la cubierta inicial abrió pausa, ajustó el volumen general de 100 % a 95 % y continuó. Recorrió las cinco escenas con las cuatro transiciones por E y completó por F las conversaciones de Coby, la advertencia de los espadachines, la reacción de Coby, la advertencia del pistolero y la entrada de Alvida.

En la arena se observaron las dos fases, el estado vulnerable con 1 HP y un Bazooka fallido antes del remate obligatorio con Bazooka. Se registró un solo evento `Defeated`, la pose `Defeat_08`, el diálogo de victoria de 3,20 segundos y la pantalla final. Enter inició otra partida con 100 HP, tres vidas y 100 PE. [Registro de teclado](../Logs/LEVEL-011/victory/recorrido-teclado.txt) · [Resultado XML](../Logs/LEVEL-011/victory/Journey.xml)

### Capturas en Windows

El ejecutable Windows x64 se compiló con Unity 6000.6.7f1. La sonda temporal usó entrada de teclado simulada y `ScreenCapture` sobre fotogramas de D3D11 a 1280 × 720. El jugador volvió al menú con el reloj restaurado y Salir cerró el proceso con código 0. [Compilación](../Logs/LEVEL-011/capturas/Windows-build.log) · [Ejecución](../Logs/LEVEL-011/capturas/Windows-visible.log) · [Código de salida](../Logs/LEVEL-011/capturas/codigo-salida.txt)

- [Menú principal](../Logs/LEVEL-011/capturas/01-menu-principal.png)
- [Controles](../Logs/LEVEL-011/capturas/02-controles.png)
- [Configuración con volumen general al 95 %](../Logs/LEVEL-011/capturas/03-configuracion.png)
- [Pausa en la cubierta inicial](../Logs/LEVEL-011/capturas/04-pausa.png)

## Archivos y Git

- Escena, flujo y aspecto del menú en `Assets/_Game/Scenes/ShipMainMenu.unity` y `Assets/_Game/Scripts/Core/ShipMenus.cs`, con sus metadatos.
- Ajustes del build en `ProjectSettings/EditorBuildSettings.asset`.
- Mezcla y preferencias en `Assets/_Game/Scripts/Audio/ShipAudio.cs`.
- Protección de entrada en `DefenseTraining`, `LuffyAttackInput`, `LuffyDefense`, `LuffyPistol`, `LuffyGatlingGun`, `LuffyBazooka`, `DeckExit`, `DeckStory` y `LuffyInput`.
- Pruebas en `Assets/_Game/Tests/PlayMode/ShipMenuTests.cs` y las verificaciones del build en `DeckTransitionAssetTests.cs` y `PrototypeMovementSceneTests.cs`.
- Evidencias en [Logs/LEVEL-011](../Logs/LEVEL-011/) y [manifiesto SHA-256](../Logs/LEVEL-011/SHA256.txt).

Se preservaron la modificación previa de `AlvidaCombatPreview.unity`, `organizationId` y el stash de Coby `94cc8cd`. Los cambios quedan sin commit ni push en `feature/alvida-boss`.
