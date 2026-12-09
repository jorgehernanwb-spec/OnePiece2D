# ALVIDA-012D.4 — Continuidad final de Hit

Revisión en `feature/alvida-boss` sobre GIT-015 (`15b430d7563c40e523c0c4b9e92142800a1364f1`). El árbol estaba limpio al comenzar. Se conservaron los cuatro respaldos, los informes ALVIDA-012D.2 y ALVIDA-012D.3 y el stash de Coby `94cc8cd`. Las primeras comparaciones se generaron antes de editar recursos.

## Diagnóstico y cambio

Las posiciones siguientes se estimaron visualmente en píxeles, con origen arriba a la izquierda y con Idle centrado en el mismo ancho de referencia. El ángulo indica la dirección del mango desde el puño hacia la cabeza de la maza, con el eje vertical positivo hacia abajo.

| Pose | Centro de la cabeza | Ancho visible aprox. | Puño | Ángulo aprox. |
| --- | --- | --- | --- | --- |
| Hit_01 | (153, 349) | 130 px | (260, 326) | +168° |
| Hit_02 | (154, 396) | 120 px | (250, 366) | +163° |
| Hit_03 | (388, 402) | 130 px | (260, 322) | +32° |
| Hit_04 anterior | (238, 406) | 120 px | (335, 349) | +150° |
| Hit_04 actual | (488, 323) | 120 px | (383, 321) | +1° |
| Idle_01 | (530, 170) | 120 px, cabeza alargada en diagonal | (361, 265) | −29° |

Solo se modificó `Assets/_Game/Art/Characters/Alvida/ALVIDA-011/Hit/Hit_04.png`. Se recolocaron y redibujaron la manga, el puño y el mango, y se situó la cabeza redonda frente al torso. En `03 → 04` se mantiene el avance lateral y comienza la subida. En `04 → Idle` continúa la subida con un ángulo más cercano al agarre de reposo. Los centros dibujan un recorrido ascendente en vez de retroceder al lado opuesto del cuerpo. Se conservan la cabeza, el torso, la postura general y las botas de `04`. Los cuatro sprites mantienen la resolución, el pivote, los 206 PPU y la fila de apoyo 474, con cero píxeles debajo.

## Candidatos descartados y pendientes

El redibujo completo alteraba rostro, textura y ropa. La primera composición localizada situaba la cabeza demasiado a la derecha y dejó un fragmento de la antigua mano debajo del puño. Una revisión intermedia dejó un resto del perfil anterior junto al hombro, retirado en la versión final. Los tres intentos quedaron fuera de `Assets`.

La cabeza redonda de Hit todavía se transforma en la cabeza alargada de Idle. La mano y el hombro suben al volver a Idle, cuya cabeza se dibuja más alta y cuyo torso es menos ancho. Se conserva el gesto de reacción y no se reescaló el cuerpo. Si se busca un empalme más estrecho, hace falta una pose de recuperación dibujada a partir del modelo definitivo de Alvida y una referencia aprobada que unifique la forma del arma. La aprobación artística sigue abierta.

## Evidencia

- GIF de cuatro cuadros a 0,15 s cada uno, seguido por una pausa de referencia en Idle. [Antes](../Logs/ALVIDA-012D.4/comparaciones/Hit-Idle-original.gif) · [Después](../Logs/ALVIDA-012D.4/comparaciones/Hit-Idle-candidato.gif)
- [Hit_03 → Hit_04 → Idle con Flip X](../Logs/ALVIDA-012D.4/comparaciones/03-04-Idle.png)
- [Antes y después sobre tres fondos](../Logs/ALVIDA-012D.4/comparaciones/Hit-antes-despues.png)
- [Superposición de siluetas con la pose anterior e Idle](../Logs/ALVIDA-012D.4/comparaciones/siluetas.png)

## Unity

La inspección en Game View quedó pendiente. La habilidad de control de Windows identificó el editor, pero la activación de la ventana agotó el tiempo de espera en ambos intentos. La inspección artística se hizo con las láminas y los GIF.

Con el PNG final verificado por SHA-256 en la copia temporal, Unity 6000.6.7f1 aprobó **150/150 EditMode** y **154/154 PlayMode**. Pasaron la prueba de reacción a daño, Flip X y retorno a Idle, las pruebas de prioridad de Defeat y la de remate real con Bazooka. [EditMode XML](../Logs/ALVIDA-012D.4/validacion-final/EditMode.xml) · [PlayMode XML](../Logs/ALVIDA-012D.4/validacion-final/PlayMode.xml)
