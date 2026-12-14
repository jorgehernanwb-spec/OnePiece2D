# RELEASE-001 — Entrega de OnePiece2D para Windows x64

El 14 de diciembre de 2026 se preparó la entrega con Unity 6000.6.7f1. El [PR #5](https://github.com/jorgehernanwb-spec/OnePiece2D/pull/5) se abrió como borrador desde `feature/alvida-boss` hacia `main`. La fusión queda pendiente de aprobación.

## Versión entregada

- [Estabilización 1bcd5ae](https://github.com/jorgehernanwb-spec/OnePiece2D/commit/1bcd5ae) incluye el seguimiento de Coby, las regresiones de escaleras, la sincronización de la prueba de Bazooka y el informe de LEVEL-012B.
- [Integración e44ab51](https://github.com/jorgehernanwb-spec/OnePiece2D/commit/e44ab517414e5a160397066a601a1914b9539354) incorpora `main` en la rama de trabajo sin conflictos. COBY-004 aporta ocho PNG con transparencia corregida, la prueba de recursos y su documentación.
- Se validó y compiló el contenido de Git de `e44ab51`. Los cambios posteriores son de documentación. La edición local de `AlvidaCombatPreview.unity` quedó fuera de los commits y de las copias de validación.

La comparación con `21c65b7` no mostró ajustes de dificultad que revertir. Se conservaron las estadísticas, los 38 piratas distribuidos en grupos de 8, 8, 8 y 14, las dos fases de Alvida y el remate obligatorio con Bazooka. El cierre no altera las mecánicas aprobadas, las secuencias de animación, los escenarios ni la interfaz.

## Resultados tras integrar main

| Prueba | Resultado | Evidencia local en `Logs/RELEASE-001` |
| --- | --- | --- |
| EditMode | 164/164 | `EditMode.xml` |
| PlayMode Direct3D 11 | 176/176 | `D3D11.xml` |
| PlayMode sin gráficos | 176/176 | `Headless.xml` |
| Recorrido por teclado en PlayMode D3D11 | 1/1 | `Journey.xml` y `Journey/recorrido-teclado.txt` |

La prueba inició una partida desde Jugar y comprobó las cuatro transiciones, cinco conversaciones, ambas oleadas superiores y la derrota de los 38 piratas. Alvida quedó vulnerable a 1 HP, sobrevivió a un Bazooka fuera de alcance y cayó con el siguiente. Luffy terminó con 43,5 HP y una vida. Se registró un único evento de derrota, un diálogo de 3,20 segundos y el reinicio limpio con Enter.

## Distribución

El [README](../README.md) contiene los controles y la instalación. Se entrega la carpeta completa o el ZIP. Los binarios y registros permanecen fuera de Git. Las compilaciones anteriores se conservaron.

- Ejecutable local en `C:\Proyectos\OnePiece2D\one piece\Builds\OnePiece2D-FINAL\One Piece 2D.exe`
- Paquete local en `C:\Proyectos\OnePiece2D\one piece\Builds\OnePiece2D-FINAL.zip`
- SHA-256 del ejecutable `9806ABDE4A406ED68647E9505852C49F6AA72A372F4F084E2AA2821AFFEA57A2`
- SHA-256 del ZIP `6F6286BEA02D029A018486AE0A31B1C2475CDC1A8FEB1F708E18A69DD54783F0`

Unity informó `Succeeded`, `StandaloneWindows64` y `BuildOptions.None`, sin Development Build ni Script Debugging. Se verificaron las seis escenas, la cabecera AMD64 y el contenido de los 217 archivos del ZIP mediante SHA-256.

## Comprobación fuera del Editor

El primer arranque respondió y cerró con código 0, aunque la captura de la ventana oculta salió negra. En una ventana interactiva se verificó el menú. La primera entrada sintética de Enter no inició la partida. En otra ejecución, una pulsación de 220 ms abrió la bodega inferior con el diálogo inicial, los personajes y la interfaz visibles. Las tres ejecuciones cerraron con código 0. El recorrido completo hasta Alvida se hizo en PlayMode. Las capturas válidas son `StartMenu.png` y `Gameplay.png` en la carpeta local de evidencias.

Unity informó cero errores y dos advertencias de compilación. El registro muestra dos avisos de rasterización conservadora no compatible para `Hidden/ChartRasterizerHardware`. El reproductor señaló pases de posprocesado no disponibles, incluidos Bloom y profundidad de campo, y avisos de liberación de recursos al cerrar Direct3D 12. No se observaron excepciones ni bloqueos durante la prueba de arranque. Se mantuvo la configuración gráfica aprobada.
