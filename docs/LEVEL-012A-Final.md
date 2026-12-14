# LEVEL-012A — Reestructuración final del barco pirata

Implementación posterior a GIT-032 sobre `feature/alvida-boss` y `dee728a5f244e6cc6632f10b96476fcd1bb40145`. Esta versión queda en un documento separado del LEVEL-012A anterior.

| Tramo | Espadachines | Corpulentos | Pistoleros | Total |
| --- | ---: | ---: | ---: | ---: |
| Planta 1 | 8 | 0 | 0 | 8 |
| Planta 2 | 6 | 0 | 2 | 8 |
| Planta 3 | 4 | 2 | 2 | 8 |
| Planta 4, primera oleada | 2 | 2 | 2 | 6 |
| Planta 4, segunda oleada | 6 | 1 | 1 | 8 |
| Total | 26 | 5 | 7 | 38 |

Se conservó el recorrido interior con tres escaleras y la conexión horizontal previamente aprobada entre las dos habitaciones intermedias. La primera salida al exterior sigue siendo la arena. Los 8 piratas de cada una de las tres primeras plantas están presentes al entrar. En el interior superior, los ocho refuerzos se activan juntos tras asentarse las seis derrotas iniciales, con el aviso y los tres segundos de espera existentes. Se reutilizaron los prefabs, la coordinación de espadachines, el registro de objetivos, los puntos de reaparición y el estado compartido al confirmar las salidas con E. Los tres primeros espadachines conservan sus identificadores narrativos.

## Arena y Alvida

La cubierta exterior tiene un collider continuo de 24 unidades, con superficie horizontal a y=0. Luffy entra en x=−8,6 y Alvida aparece en x=7. La cámara sigue a Luffy dentro de los límites del buque. Retiré la separación entre plataformas y reutilicé el arte del barco para una tabla corrida de madera, bordas, mástiles, velas, cabos, mar y cielo. El fondo es decorativo.

Revisé la línea de apoyo de Walk, Sweep, Smash e Impact a partir de las filas opacas de sus sprites. La corrección de Smash ahora entra y sale gradualmente por fotograma y el desplazamiento de Impact disminuye en sus extremos. Se mantienen el Animator, la cadencia de los clips, las siluetas originales, las hitboxes, los tiempos y estadísticas de Alvida, sus 750 HP y el remate con Bazooka.

## Pruebas y compilación

Recorrido por teclado en PlayMode D3D11 **1/1**. Luffy derrotó a los 38 piratas y a Alvida con el remate obligatorio de Bazooka. Terminó con **33,5 HP y una vida**. Se comprobaron las cuatro salidas, los cinco diálogos, ambas fases y el reinicio con Enter. La prueba utilizó un paso de captura de 0,01 s y volvió a tiempo normal para medir el diálogo final de 3,20 s. En la planta 3 el margen bajó a 8,8 HP y en adelante se perdieron dos vidas. Las estadísticas de combate se conservaron. [Registro del recorrido](../Logs/LEVEL-012A-Final/victory-refined-adaptive-kite-final/recorrido-teclado.txt) · [Telemetría](../Logs/LEVEL-012A-Final/victory-refined-adaptive-kite-final/zonas.tsv) · [Captura de la victoria](../Logs/LEVEL-012A-Final/victory-refined-adaptive-kite-final/27-fin-del-nivel.png)

Las pruebas focalizadas de transiciones, suelo, audio y cierre pasaron **5/5**. En la prueba de arena se observó que Luffy conservó sus HP al aparecer y caminó a través de la antigua abertura sin saltar. Las pruebas de activos validan la posición de ambos personajes, los límites de cámara y la composición y orden de las oleadas. [Resultados focalizados](../Logs/LEVEL-012A-Final/accesos-final/Resultado.xml)

- EditMode **164/164**. [Resultado](../Logs/LEVEL-012A-Final/tests-entrega/EditMode.xml)
- PlayMode **173/174**. [Resultado](../Logs/LEVEL-012A-Final/tests-entrega/PlayMode.xml)
- PlayMode-D3D11 **174/174**. [Resultado](../Logs/LEVEL-012A-Final/tests-entrega/PlayMode-D3D11.xml)

La primera suite completa sin gráficos pasó 174/174. En la repetición final falló de forma intermitente la espera de extensión de Bazooka en una escena de pruebas, mientras la ejecución completa con D3D11 aprobó ese caso. El reintento aislado sin gráficos pasó 1/1 antes de iniciar la compilación de desarrollo. [Primera suite sin gráficos](../Logs/LEVEL-012A-Final/tests-final/PlayMode.xml) · [Reintento focalizado](../Logs/LEVEL-012A-Final/reintento-bazooka/Resultado.xml)

Compilación de desarrollo Windows x64 completada con código 0. Se verificaron el encabezado PE y las seis escenas incluidas. [Ejecutable](../Builds/LEVEL-012A-Final-DEV-20261213-122944/One%20Piece%202D.exe) · [Verificación](../Logs/LEVEL-012A-Final/Windows-verificacion.txt)

## Validación manual en Unity

1. Abra el proyecto en Unity 6000.6.7f1 y ejecute `ShipMainMenu`. Entre con **Jugar**.
2. Recorra los cuatro interiores. Verifique el reparto, use **E** en los accesos y compruebe que la segunda oleada de la planta superior espera a las seis primeras derrotas y que la escalera permanece cerrada hasta abatir a los ocho refuerzos.
3. Al llegar a la cubierta, observe los dos puntos de aparición y recorra la antigua abertura caminando. Compare los pies y la escala de Alvida al pasar de reposo a desplazamiento, ataques y recuperación.
4. Verifique los especiales **L / I / U**, el remate obligatorio con Bazooka, el cierre y **Enter** para reiniciar. Compruebe además el reinicio con **R** tras Game Over.

Las escenas modificadas en `Assets/_Game/Scenes` son `PrototypeMovement.unity`, `PrototypeForwardDeck.unity`, `PrototypeCargoDeck.unity`, `PrototypeAftDeck.unity` y `AlvidaArena.unity`. También cambiaron `AlvidaAttackPresentation.cs`, `AlvidaArena-Final.png` y su metadato, `DeckTransitionAssetTests.cs`, `DeckTransitionTests.cs` y `LuffyMovementTests.cs`. La validación manual por el usuario queda pendiente. El seguimiento ocasional de Coby en escaleras, documentado antes, sigue pendiente. `AlvidaCombatPreview.unity` conserva su modificación preexistente. [Evidencias](../Logs/LEVEL-012A-Final/)
