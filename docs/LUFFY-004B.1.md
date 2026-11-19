# LUFFY-004B.1 — Espadachín, defensa y derrota de Luffy

## 1. Diagnóstico

| Síntoma | Hallazgo |
| --- | --- |
| Botas desalineadas | El prefab tenía un offset Y del collider de +0,150728. Los pivotes seguían anclados a una base local de −0,825, mientras que la base física efectiva quedaba en −0,674272. Se recalibraron los 40 pivotes a la base real sin cambiar el collider, los PNG ni los 206 PPU. |
| Vida baja con resistencia estable | El sable ya activaba el bloqueo si Luffy estaba en tierra, mirando al origen y fuera de un ataque. La barra única y el total de vida en texto no distinguían un corte directo, un golpe desde atrás y el daño residual de un bloqueo. La verificación final distingue esos casos. Se unificó la posición de origen y receptor con la del Rigidbody2D para evitar lecturas inconsistentes cerca del contacto. |
| Luffy seguía activo con 0 HP | El receptor limitaba los puntos a cero y carecía de una transición de derrota. El flujo existente de caída en un hueco solo reposicionaba al personaje. |
| El espadachín se detenía al cambiar de plataforma | El motor comprobaba apoyo y obstáculos para caminar, pero carecía de impulso vertical y de un cálculo de trayectorias de salto. |

El nuevo pivote usa `base visible en píxeles − base local del collider × PPU`, relativo a la altura del lienzo. Los dibujos mantienen su escala y la diferencia de altura aproximada del 6 % respecto de Luffy. Las poses de caída siguen usando su propia base visible.

## 2. Archivos y responsabilidades

| Archivo | Cambio |
| --- | --- |
| `Assets/_Game/Scripts/Enemies/SwordsmanJumpPlanner.cs` | Nuevo. Busca apoyos en la dirección del jugador y valida el arco y el espacio del collider antes de lanzar. |
| `Assets/_Game/Scripts/Enemies/PirateSwordsman.cs`, `SwordsmanMotor.cs`, `SwordsmanPresentation.cs` | Integran el estado Jump y retoman persecución o ataque tras el apoyo. El sable cesa si Luffy es derrotado. |
| `Assets/_Game/Scripts/Combat/AttackHitbox.cs`, `LuffyDefense.cs` | Usan posiciones físicas para el bloqueo y notifican el resultado del impacto y la derrota. |
| `Assets/_Game/Scripts/Player/LuffyDefeat.cs` | Nuevo. Cancela control, combate y presentación activa, y permite reintentar con R. |
| `Assets/_Game/Scripts/Combat/DefenseTraining.cs` | Muestra barras separadas, estado de guardia, resultado y aviso de derrota. |
| `Assets/_Game/Prefabs/PirateSwordsman.prefab`, `Assets/_Game/Scenes/PrototypeMovement.unity` | Conectan el planificador y la derrota al prefab y a la escena existente. |
| `Assets/_Game/Art/Characters/PirateSwordsman/**/*.png.meta` | Recalibración de pivotes manteniendo referencias y configuración de escala. |
| `Assets/_Game/Tests/EditMode/SwordsmanRulesTests.cs`, `Assets/_Game/Tests/PlayMode/LuffyMovementTests.cs` | Añaden casos de ajuste de pivote, trayectoria, derrota y reintento, y amplían los de defensa. |

## 3. Funcionamiento y parámetros

- La guardia frontal con Shift conserva el coste de **25** y el **35 %** de daño residual. Sin guardia o desde atrás se aplica el daño completo y la resistencia se conserva. El HUD separa los recursos y distingue daño directo, golpe por detrás, bloqueo y ruptura. El daño no bloqueado destaca brevemente mediante un destello visual.
- A cero de vida una señal única desactiva el motor, cancela la hitbox de ataque e impide recibir más daño o mantener guardia. La pose provisional usa Crouch atenuada y el texto **Derrotado · R para reintentar**. R recarga la escena completa y restablece vida, resistencia, enemigos y punto inicial. Las caídas normales siguen usando el reposicionamiento existente.
- El planificador usa la gravedad del Rigidbody2D y la rama descendente del arco. Comprueba apoyo bajo la anchura del collider y barre su volumen por la trayectoria. Solo inicia un salto desde un apoyo y evita arcos que atraviesen sólidos. Si no hay ruta, el enemigo se detiene antes del hueco o el obstáculo.
- El Inspector permite ajustar velocidad vertical inicial (**8,7**), velocidad horizontal máxima de salto (**4,7**), búsqueda horizontal (**3,6**), subida máxima (**1,5**) y bajada máxima (**1,0**). El combate y las reacciones pueden interrumpir la persecución. La derrota del espadachín conserva sus tiempos de 2 y 0,5 segundos.

## 4. Validación manual

1. Abre `PrototypeMovement`, cruza el primer hueco y observa las botas del espadachín en Idle, Walk, corte y derribo con Gizmos de colliders visibles.
2. Mira de frente al espadachín y recibe un golpe con Shift, sin Shift y mirando al lado contrario. Compara las dos barras y el texto del impacto. Mantén la guardia hasta agotarla y después suelta Shift para recuperar resistencia.
3. Recibe daño hasta quedar a cero. Prueba caminar, saltar, atacar y defender. Pulsa R y comprueba que Luffy vuelva al inicio con los dos recursos al máximo.
4. Desde la segunda cubierta, sube a la primera plataforma elevada. Espera a que el espadachín localice el apoyo, salte y reanude su persecución. Para comprobar un arco bloqueado, coloca temporalmente un collider alto en la trayectoria y verifica que no lo atraviese.

## 5. Pruebas y pendientes

- Unity 6000.6.7f1 ejecutó las suites completas con la escena y los recursos entregados. **68/68 EditMode y 48/48 PlayMode**, sin errores de compilación C#.
- Se verificaron los pivotes de Idle, Walk, corte y caída, el daño de sable y el consumo exclusivo del bloqueo frontal, la ruptura, el estado de derrota único, el bloqueo de controles, R y la restauración de recursos. También se verificaron el salto a un apoyo elevado, el aterrizaje y la vuelta al ataque, el rechazo de una pared y de un hueco sin apoyo, y las regresiones anteriores.

El espadachín usa provisionalmente un fotograma de Walk en el aire. Faltan dibujos específicos de salto y caída aérea, y una pose definitiva de derrota de Luffy. La apariencia en Game queda pendiente de revisión interactiva.
