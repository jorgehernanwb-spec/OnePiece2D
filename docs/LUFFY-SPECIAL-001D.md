# LUFFY-SPECIAL-001D — Revalidación de Pistol y diagnóstico de capas

## Integración revisada

Se revisaron los cambios locales de 001A, 001B y 001C sobre `258fa284bdec52466e2470e772f725fd14c883c9`. Cada una de las escenas `PistolCombatPreview`, `GatlingCombatPreview` y `BazookaCombatPreview` contiene un componente `LuffyPistolPresentation` con referencias a los mismos 21 PNG (9 de cuerpo, 6 de brazo y 6 de puño). El Animator compartido es `Luffy_Idle_01.controller`, con `CombatIdle` y los clips existentes. La presentación de Pistol elige las nueve exposiciones a partir de la fase y del progreso del ataque. El cuerpo normal se oculta durante la presentación y vuelve al terminar o cancelar.

La revisión del código y de los resultados históricos confirma la configuración de L, 22 HP, alcance de 3,20, 20 PE, 2 s de enfriamiento y ventana de impacto nominal de 0,28 a 0,38 s. Los registros históricos incluyen ataques aceptados y rechazados, un único impacto sobre Alvida, ambas orientaciones, retracción, cancelación y vuelta a `CombatIdle`. [Informe y evidencia de 001C](LUFFY-SPECIAL-001C.md)

## Unity y licencia

El proyecto, la instalación y Unity Hub señalan Unity 6000.6.7f1. El proceso de herramientas restringido se identifica como `codexsandboxoffline`. Los intentos de esta etapa se ejecutaron como `jorge` en la sesión de Windows 1, usando la copia temporal de pruebas. El registro aprobado del 9 de diciembre resolvió los permisos de licencia por el canal `LicenseClient-jorge`. Los intentos del 10 de diciembre conectaron con ese mismo canal, pero informaron falta de token, cero permisos de licencia coincidentes y un código de salida 198. El canal identifica al cliente de licencias, y por sí solo no demuestra la identidad del proceso que produjo el registro histórico. El fallo se reprodujo con `-batchmode -nographics` en EditMode y con `-batchmode -force-d3d11` en PlayMode.

Unity Hub 4.0.2, en **Ajustes → Licencias**, mostraba una licencia **Personal** activada el 2 de noviembre de 2026. Una activación registrada en el Hub y el permiso que el Editor recibe al iniciar son comprobaciones distintas. Para reactivar desde la sesión habitual de Windows, abre **Unity Hub**, comprueba la cuenta en **Menú de usuario**, abre **Ajustes → Licencias** y pulsa **Actualizar**. Si la licencia ya no figura y corresponde a tu cuenta, selecciona **Añadir licencia → Obtener una licencia Personal gratuita** y completa los pasos del Hub. Si tu organización usa una licencia asignada, inicia sesión con la cuenta que tiene el puesto asignado. Verifica la licencia en el Hub y abre el proyecto con **6000.6.7f1**. [Activación en línea de Unity](https://docs.unity3d.com/es/current/Manual/OnlineActivationGuide.html)

Se abrió el Hub y se pulsó **Actualizar**. El siguiente proceso de Unity, ejecutado como `jorge`, volvió a resolver los permisos de licencia y entró en el Test Runner. El Hub todavía mostraba la actualización en curso durante esta comprobación. La recuperación del Editor queda confirmada por su registro y por el XML nuevo de EditMode. [Registro de arranque](../Logs/LUFFY-SPECIAL-001D/EditMode-Hub.log)

## Capas y Coby

La única Sorting Layer definida es `Default`. En `PistolCombatPreview`, Coby está a X 1,45 respecto de la raíz inicial de Luffy en X 0. Ambos están en Z 0 y la cámara es ortográfica. Coby usa su renderer hijo `Coby Visual`. El `Visual` normal de Luffy y `Coby Visual` tienen orden 0. En tiempo de ejecución Pistol crea tres hijos directos de Luffy que heredan la capa de su `Visual` y usan órdenes 0 para cuerpo, 1 para brazo y 2 para puño. El escenario de fondo usa orden −1. No hay un `SortingGroup` que aísle los tres renderers de Pistol.

Las capturas de 001C y 001D muestran el mismo cruce en el ataque hacia la derecha. El brazo pasa brevemente por la parte superior de la cabeza de Coby, que está entre Luffy y el blanco de entrenamiento. El orden 1 sitúa el brazo delante de su renderer de orden 0. Se distinguen la cara y la silueta de Coby, la unión del brazo y el blanco del ataque. Hacia la izquierda el trayecto va hacia Alvida y queda al otro lado de Coby. El cruce es coherente con el orden de capas y las capturas nuevas no muestran un defecto que requiera corregirlo. Si una futura revisión muestra una pérdida de legibilidad, la primera prueba localizada sería ajustar el encuadre o la disposición de una copia de la escena de prueba, con el orden cuerpo–brazo–puño intacto. [Impacto hacia la derecha, 001D](../Logs/LUFFY-SPECIAL-001D/evidencia/Impacto-Derecha.png) · [Ataque hacia Alvida, 001D](../Logs/LUFFY-SPECIAL-001D/evidencia/Pistol-Izquierda.gif)

## Pruebas y capturas

| Ejecución | Referencia de 001C | Nueva ejecución de 001D |
| --- | ---: | --- |
| EditMode completo | 153/153 | [153/153](../Logs/LUFFY-SPECIAL-001D/EditMode-Hub.xml) |
| PlayMode completo | 156/156 | [156/156](../Logs/LUFFY-SPECIAL-001D/PlayMode-Hub.xml) |
| EditMode filtrado por `LuffyPistol` | — | [7/7](../Logs/LUFFY-SPECIAL-001D/EditMode-Pistol.xml) |
| PlayMode filtrado por `LuffyPistol` | — | [7/7](../Logs/LUFFY-SPECIAL-001D/PlayMode-Pistol.xml) |
| PlayMode con cámara | 3/3 | [3/3](../Logs/LUFFY-SPECIAL-001D/Captura.xml) |

Los intentos iniciales de 001D terminaron con código 198 y no generaron XML. Tras recuperar el acceso al Editor, las suites completas y filtradas terminaron sin fallos. El filtro repite pruebas incluidas en los totales completos. Las suites completas incluyen las pruebas de Alvida, Gatling y Bazooka. [EditMode inicial](../Logs/LUFFY-SPECIAL-001D/EditMode.log) · [PlayMode inicial](../Logs/LUFFY-SPECIAL-001D/PlayMode.log)

Las capturas nuevas proceden de la cámara de Unity en PlayMode con D3D11. La sonda se añadió temporalmente a la copia de pruebas y se retiró al finalizar. Los CSV registran las nueve exposiciones en ambas direcciones y el paso a exposición 0 cuando termina la recuperación. Tomando como origen la primera muestra de preparación, la primera muestra de impacto aparece a +0,28 s y la primera de retracción a +0,38 s en ambas direcciones. El puño alcanza 3,20 unidades al abrirse Impact. La prueba contra Alvida verifica la bajada de 750 a 728 HP. El registro de cancelación pasa de exposición 3 a 0 y deja de mostrar brazo y puño.

| Captura nueva de 001D | Archivos |
| --- | --- |
| Derecha con Coby, extensión máxima, retracción y vuelta a CombatIdle | [GIF](../Logs/LUFFY-SPECIAL-001D/evidencia/Pistol-Derecha.gif) · [Nueve exposiciones](../Logs/LUFFY-SPECIAL-001D/evidencia/Nueve-exposiciones-Derecha.png) · [CSV](../Logs/LUFFY-SPECIAL-001D/runtime/Derecha/frames.csv) |
| Izquierda contra Alvida | [GIF](../Logs/LUFFY-SPECIAL-001D/evidencia/Pistol-Izquierda.gif) · [Nueve exposiciones](../Logs/LUFFY-SPECIAL-001D/evidencia/Nueve-exposiciones-Izquierda.png) · [CSV](../Logs/LUFFY-SPECIAL-001D/runtime/Izquierda/frames.csv) |
| Cancelación durante la extensión | [GIF](../Logs/LUFFY-SPECIAL-001D/evidencia/Pistol-Cancelacion.gif) · [CSV](../Logs/LUFFY-SPECIAL-001D/runtime/Cancelacion/frames.csv) |

## Git

La rama sigue en `feature/alvida-boss` sobre `258fa284`, con los cambios de 001A–001C sin preparar y el stash de Coby `94cc8cd` intacto. Esta etapa añade este informe y los registros locales en `Logs/LUFFY-SPECIAL-001D/`, ignorados por Git.
