# ALVIDA-012E.1 — Validación visual y apoyo final de Defeat

Rama `feature/alvida-boss`, base `15b430d7563c40e523c0c4b9e92142800a1364f1`. Se conservaron las copias de las ocho poses, el PNG local de Hit_04, `docs/ALVIDA-012D.4.md` y el stash de Coby `94cc8cd`.

## Diagnóstico y corrección

Se revisó toda la caída. En `Defeat_07` y en el `08` anterior la cabeza de la maza llega a la cubierta, en la fila 475 desde arriba, mientras el borde visible del cuerpo a la derecha de la maza termina en 451 y 455, respectivamente. La separación ya existe en el alfa de los PNG. Al final, la maza en primer plano acentúa el hueco bajo el abrigo y la cadera. Las piernas flexionadas y las dos botas corresponden a la pose caída.

El redibujo completo se descartó porque cambiaba los rasgos y el contorno, y mantenía el cuerpo separado de la línea de la maza. Se compuso un segundo candidato separando la maza y el mango del cuerpo, y se asentó la pose 20 px en vertical sin escalarla. El pequeño solape bajo el mango se recompuso con el color del abrigo. La maza y el efecto conservan su posición. El cuerpo alcanza ahora la fila 475, sin extender el soporte por debajo. El movimiento de `07 → 08` se lee como el último asentamiento de la caída. Queda un descenso más visible de la cabeza y la cadera en ese empalme. Si hace falta repartirlo entre dos poses, se puede estudiar una variante de `07` fuera de `Assets`.

Se integró únicamente `Assets/_Game/Art/Characters/Alvida/ALVIDA-011/Defeat/Defeat_08.png`. `Defeat_07` y los demás cuadros permanecen intactos. Se conservan 768 × 512, 206 PPU, pivote (384, 37), el clip de ocho fotogramas y 1,68 s y la pose final permanente.

## Comparaciones

- [Secuencia completa antes y después sobre tres fondos](../Logs/ALVIDA-012E.1/comparaciones/Defeat-antes-despues.png)
- [Defeat_07 → Defeat_08 con línea de cubierta y Flip X](../Logs/ALVIDA-012E.1/comparaciones/07-08.png)
- [Superposición de siluetas](../Logs/ALVIDA-012E.1/comparaciones/siluetas.png)
- [GIF original](../Logs/ALVIDA-012E.1/comparaciones/Defeat-original.gif) y [GIF con el apoyo corregido](../Logs/ALVIDA-012E.1/comparaciones/Defeat-candidato.gif). Los primeros siete cuadros usan los intervalos del clip. La última pose se mantiene un segundo para inspección y en Unity permanece hasta reiniciar el encuentro.

## Unity

Game View respondió al activar Unity y abrir `AlvidaCombatPreview`. [Captura de Idle en Game View](../Logs/ALVIDA-012E.1/GameView-Idle.png). Las pruebas PlayMode existentes verifican resultados funcionales y no guardan imágenes. Para las otras poses se usó la cámara de esa misma escena en la copia temporal, muestreando los clips existentes en momentos exactos. El render de Idle muestra la pose de retorno, y la transición efectiva se comprobó por separado en PlayMode.

La cámara confirma que el cuerpo de `08` baja hasta el nivel de la maza, con el pequeño margen común sobre la cubierta que también se ve en Idle. La diferencia de altura entre cuerpo y maza se corrige en el dibujo. Queda por revisar el movimiento completo en Game View a velocidad real.

[Lámina de renders Unity](../Logs/ALVIDA-012E.1/render-unity/lamina-unity.png) · [Hit_03](../Logs/ALVIDA-012E.1/render-unity/Hit_03.png) · [Hit_04](../Logs/ALVIDA-012E.1/render-unity/Hit_04.png) · [Idle](../Logs/ALVIDA-012E.1/render-unity/Idle_01.png) · [Defeat_07](../Logs/ALVIDA-012E.1/render-unity/Defeat_07.png) · [Defeat_08](../Logs/ALVIDA-012E.1/render-unity/Defeat_08.png) · [Defeat_08 Flip X](../Logs/ALVIDA-012E.1/render-unity/Defeat_08-FlipX.png)

Las suites completas aprobaron **150/150 EditMode** y **154/154 PlayMode** con los PNG de Hit y Defeat verificados por SHA-256. Las pruebas comprobaron referencias, prioridad de Defeat, remate real con Bazooka durante Vulnerable, inmovilidad, bloqueo de ataques, Flip X y permanencia de `Defeat_08`. [EditMode XML](../Logs/ALVIDA-012E.1/EditMode.xml) · [PlayMode XML](../Logs/ALVIDA-012E.1/PlayMode.xml)

El árbol de trabajo conserva los cambios locales anteriores de Hit. Esta etapa añade el PNG de `Defeat_08` y este informe.

## Pendientes conservados en GIT-016

- **Hit.** Persiste el cambio de forma de la cabeza de la maza al retomar Idle, junto con el salto de altura del hombro y del puño. Queda pendiente la aprobación visual a velocidad real. [Diagnóstico de Hit](ALVIDA-012D.4.md)
- **Defeat.** Evaluar el descenso de `Defeat_07` a `Defeat_08` a velocidad real, revisar los bordes claros restantes y confirmar que el apoyo final se vea natural durante el combate.
- **Smash, Stagger, Sweep e Impact.** Quedan las diferencias de proporciones y los halos de Smash, la base de la maza y el agarre de Stagger, los bordes y la continuidad de Sweep y los residuos de recorte de Impact. [Registro por animación](ALVIDA-012.md)
