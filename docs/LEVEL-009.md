# LEVEL-009 — Pulido visual del barco de Alvida

El trabajo parte de GIT-027, `e3a7134f8e3bd1a5aeeb7bf5ed0d3ac7ddef0d43`, en `feature/alvida-boss`. En Unity 6000.6.7f1 la línea base nueva obtuvo [160/160 EditMode](../Logs/LEVEL-009/baseline/EditMode.xml) y [164/164 PlayMode sin gráficos](../Logs/LEVEL-009/baseline/PlayMode.xml). La referencia histórica dio 164/164 con D3D11 y documentó dos fallos sensibles a la cadencia en una corrida anterior. [LEVEL-008](LEVEL-008.md)

## Cambios

| Área | Causa y ajuste |
| --- | --- |
| Entrenamiento inicial | El blanco de práctica y el tirador de defensa eran rectángulos tintados que usaban el sprite del piso. Sus renderizadores ahora usan un blanco de madera y un poste de tiro, con siluetas distintas y orden detrás de los actores. Sus posiciones, pivotes centrados, áreas de 0,54 × 1,45 y 0,52 × 1,42, y componentes se conservaron. Los sprites son de 54 × 145 y 52 × 142 píxeles a 100 PPU, Point y sin compresión. El HUD existente conserva F6, F7 y F8. El aviso y los diálogos conservan su posición y condiciones. |
| Coby y Alvida | Los renderizadores compartían profundidad mientras la silueta de Alvida se extendía sobre la posición de Coby. En `LevelComplete`, al aparecer `Defeat_08`, se separa horizontalmente el sprite de Coby si intersecta el de Alvida y hay espacio en la cubierta principal. El desplazamiento es del hijo visual. El cuerpo, la IA, la navegación, la cámara y el clip de derrota mantienen su configuración. |
| Idle de Alvida | `Alvida_Idle.anim` tenía un Animation Event en 0 s con función vacía y parámetros por defecto. El Animator de `AlvidaIdlePreview` intentaba despacharlo sin un método válido. Se eliminó esa entrada residual, conservando los fotogramas y las referencias a los controladores. [Advertencia original](../Logs/LEVEL-001/Sonda-final.log) · [Verificación nueva](../Logs/LEVEL-009/009-C/results.xml) |
| Gatling Gun | Durante el relevo quedaba habilitado el puño saliente junto al de entrada. El brazo saliente conserva la retracción detrás de Luffy y el puño visible pertenece al golpe entrante. Las pruebas comprobaban el antiguo solapamiento y ahora comprueban su ausencia. Conservan las 19 exposiciones, ocho impactos, alternancia, tiempos y 5 HP por golpe. |
| Bazooka | La palma lejana quedaba detrás de los cuerpos junto con su brazo. Entre las exposiciones 5 y 9 ambas palmas abiertas se dibujan delante, con la palma lejana encima y su brazo detrás. La palma lejana recupera el orden de reposo fuera del empuje. La prueba mantiene la validación del contacto, los pivotes, la exposición, el daño y las fases. |

Los archivos de producción tocados son `PrototypeMovement.unity`, `AlvidaArena.unity`, los dos sprites de entrenamiento y sus metadatos en `Assets/_Game/Art/ShipDecks/`, `Alvida_Idle.anim`, `AlvidaLevelEnding.cs`, `LuffyGatlingPresentation.cs` y `LuffyBazookaPresentation.cs`. Las aserciones visuales están en `LuffyGatlingTests.cs` y `LuffyBazookaTests.cs`. Los scripts de daño, hitboxes, física, IA, diálogos, transiciones y especiales mantienen su implementación. Los sprites originales de combate mantienen sus importadores, PPU y pivotes.

## Validación focalizada

| Bloque | Evidencia |
| --- | --- |
| 009-A | [Aviso y marcadores iniciales](../Logs/LEVEL-009/009-A/results.xml) |
| 009-B | [Ruta de victoria y encuadre final](../Logs/LEVEL-009/009-B/results.xml) |
| 009-C | [Idle a velocidad normal](../Logs/LEVEL-009/009-C/results.xml) |
| 009-D | [Pruebas de Gatling](../Logs/LEVEL-009/009-D-pruebas/results.xml) · [Recorrido](../Logs/LEVEL-009/009-D/results.xml) |
| 009-E | [Pruebas de Bazooka](../Logs/LEVEL-009/009-E-pruebas/results.xml) · [Recorrido](../Logs/LEVEL-009/009-E/results.xml) |

## Comparativas de PlayMode

[Lámina con las ocho comparativas](../Logs/LEVEL-009/comparativas.png)

| Encuadre | Antes | Después |
| --- | --- | --- |
| Indicadores y aviso antes del hueco | [Antes](../Logs/LEVEL-008/final/warning/N2-aviso-antes-del-hueco.png) | [Después](../Logs/LEVEL-009/009-A/N2-aviso-antes-del-hueco.png) |
| Coby y Alvida en el cierre | [Antes](../Logs/LEVEL-008/final/victory/27-fin-del-nivel.png) | [Después](../Logs/LEVEL-009/009-E/27-fin-del-nivel.png) |
| Gatling extendido | [Antes](../Logs/LEVEL-009/especiales-antes/gatling-extension.png) | [Después](../Logs/LEVEL-009/009-E/gatling-extension.png) |
| Gatling durante la retracción | [Antes](../Logs/LEVEL-009/especiales-antes/gatling-retraccion.png) | [Después](../Logs/LEVEL-009/009-E/gatling-retraccion.png) |
| Bazooka en extensión | [Antes](../Logs/LEVEL-009/bazooka-antes/23-bazooka-final.png) | [Después](../Logs/LEVEL-009/bazooka-despues/23-bazooka-final.png) |
| Bazooka durante el impacto | [Antes](../Logs/LEVEL-009/bazooka-antes/23b-bazooka-palmas.png) | [Después](../Logs/LEVEL-009/bazooka-despues/23b-bazooka-palmas.png) |
| Bazooka durante la retracción | [Antes](../Logs/LEVEL-009/bazooka-antes/23c-bazooka-retraccion.png) | [Después](../Logs/LEVEL-009/bazooka-despues/23c-bazooka-retraccion.png) |
| Pose final de Alvida | [Antes](../Logs/LEVEL-008/final/victory/25-defeat-08.png) | [Después](../Logs/LEVEL-009/009-E/25-defeat-08.png) |

La composición de Coby se aplica al llegar a la pose final. Durante el contacto con Bazooka y el comienzo de la caída de Alvida aún pueden cruzarse los sprites de los personajes. Los marcadores de depuración permanecen accesibles para las pruebas de entrenamiento, con su nueva presentación para los objetos en escena.

El recorrido final simuló teclado con Input System. Registró el cruce del primer hueco, los combates, los especiales, las cinco conversaciones y las cuatro salidas con E. En la arena se recorrieron ambas fases, Vulnerable con 1 HP, un Bazooka fallido y el remate válido. Se observó un solo `Defeated`, `Defeat_08` separado de Coby, «¡Voy a ser el Rey de los Piratas!», el panel final y el reinicio con Enter. La prueba de cámara independiente activó Pistol, Gatling y Bazooka con sus teclas a velocidad normal y capturó Gatling extendido y las tres fases de Bazooka. [Recorrido](../Logs/LEVEL-009/bazooka-despues/recorrido-teclado.txt) · [Prueba a velocidad normal](../Logs/LEVEL-009/velocidad-normal/results.xml) · [Captura del impacto](../Logs/LEVEL-009/velocidad-normal/bazooka-impacto.png)

La ruta negativa reprodujo la caída y reaparición en la arena, Game Over y el regreso a la cubierta inicial con R. La prueba de lectura registró 3,20 segundos reales para el avance automático. Ambas aprobaron 1/1. [Game Over](../Logs/LEVEL-009/game-over/results.xml) · [Lectura](../Logs/LEVEL-009/lectura/results.xml)

## Suites completas

| Suite | Línea base | LEVEL-009 |
| --- | ---: | ---: |
| EditMode | 160/160 | [160/160](../Logs/LEVEL-009/final/EditMode.xml) |
| PlayMode sin gráficos | 164/164 | [164/164](../Logs/LEVEL-009/final/PlayMode.xml) |
| PlayMode con D3D11 | 164/164 histórico de GIT-027 | [164/164](../Logs/LEVEL-009/final/PlayMode-D3D11.xml) |

Las 12 entradas de LEVEL-009 bajo `Assets/` coinciden por hash en ambas copias usadas para las suites completas. El documento y la evidencia se mantienen en el espacio de trabajo local.

## Estado de Git

El trabajo queda local en `feature/alvida-boss`. La modificación previa de `AlvidaCombatPreview.unity`, el valor de `organizationId` y el stash `94cc8cd59a06e760290b0b2187db73a40a92f0a8` se preservaron.
