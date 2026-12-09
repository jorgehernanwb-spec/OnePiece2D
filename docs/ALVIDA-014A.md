# ALVIDA-014A — Transición Smash → Idle

Se partió de `8a29ec5ff4ba21af73f7b16f929f07318a98a005` en `feature/alvida-boss`. Se preservaron el informe local ALVIDA-013 y el stash de Coby `94cc8cd`. Los ocho PNG se copiaron fuera de `Assets` y se generaron las comparaciones iniciales antes de editar.

## Diagnóstico

La comparación sitúa los pivotes de ambos clips en el mismo punto a 206 PPU. Smash usa un lienzo de 768 × 512 con pivote (384, 37) e Idle uno de 512 × 512 con pivote (256, 37). Tras alinear el origen, se confirma que `08` conserva una postura más compacta y un hombro más bajo. La primera fila del sombrero con alfa ≥ 224 está en y=73, 53 y 17 para `Smash_07`, `Smash_08` e `Idle_01`, respectivamente. La diferencia corresponde al dibujo y a la pose.

En `07` se sujeta la maza por delante con ambas manos. El `08` original baja la cabeza redonda al otro lado del cuerpo y Idle devuelve el mango en diagonal al frente, con una cabeza alargada. El cambio de lado y el cambio de forma se distinguían en la grabación de ALVIDA-013.

En el espacio alineado de 768 × 512, con eje vertical hacia abajo, el centro aproximado de la cabeza pasa de (550, 376) en `07` a (226, 406) en el `08` original. El candidato lo sitúa en (556, 202), frente a (530, 170) en Idle. El puño de `08` sube de aproximadamente (315, 321) a (405, 270), frente a (360, 265) en Idle. Queda un levantamiento visible en `07 → 08`, coherente con la recuperación y apreciable en la grabación.

## Corrección y candidatos

Se sustituyó únicamente `Smash_08.png`. La maza redonda se eleva delante del torso y el mango queda en diagonal, con la mano cerca del agarre de Idle. Se recompuso la zona que ocupaban el arma y el antebrazo anteriores. El cuerpo, el hombro y el sombrero conservan su altura. En las zonas opacas de las suelas, las últimas filas visibles de ambos pies permanecen en y=464 y y=461. El extremo que llegaba a y=472 en el original pertenecía a la maza. No se alteró el plano de apoyo del prefab.

El redibujo completo quedó fuera de `Assets` porque cambiaba la cara, la ropa y las botas. La primera composición dejó un corte en el abrigo y restos de la mano anterior. Otra variante previa a la integración extendía un pequeño tramo de la puntera. Esos intentos quedaron en `Logs/ALVIDA-014A/`.

La grabación del PNG final en Unity 6000.6.7f1, sobre la escena aislada, confirma que desaparece el cambio de lado y que el ataque aplica 30 HP de daño. La cabeza todavía cambia de redonda a alargada al entrar en Idle y sigue visible la diferencia de proporciones y altura. También queda el borde claro cerca de las botas. La transición mejoró y la aprobación artística sigue abierta.

## Comparaciones

- [GIF original](../Logs/ALVIDA-014A/comparaciones/Smash-Idle-original.gif) y [GIF final](../Logs/ALVIDA-014A/comparaciones/Smash-Idle-candidato.gif), con ocho cuadros de Smash durante 1,40 s antes de la pausa comparativa en Idle.
- [Antes y después con Flip X](../Logs/ALVIDA-014A/comparaciones/07-08-Idle.png), [fondos oscuro, claro y azul](../Logs/ALVIDA-014A/comparaciones/Smash-antes-despues.png) y [superposición de siluetas](../Logs/ALVIDA-014A/comparaciones/siluetas.png).
- [Comparación de la cámara de Unity](../Logs/ALVIDA-014A/comparaciones/Unity-transicion-final.png) y [grabación con el PNG final](../Logs/ALVIDA-014A/evidencia/Smash-Unity-final.gif). La cámara de la escena aislada se capturó durante PlayMode por lotes.

## Pruebas y Git

Con el PNG final verificado por SHA-256, las suites completas aprobaron 150/150 EditMode y 154/154 PlayMode. La comprobación visual aislada del PNG final aprobó 1/1. Las suites confirmaron el inicio y retorno a Idle, orientación, los 30 HP de daño, prioridad de Defeat y remate real mediante Bazooka. El clip conserva los ocho cuadros, 1,40 s y reproducción sin bucle. Se mantuvieron metadatos, Animator, scripts e hitboxes. [EditMode](../Logs/ALVIDA-014A/EditMode.xml) · [PlayMode](../Logs/ALVIDA-014A/PlayMode.xml) · [Captura final](../Logs/ALVIDA-014A/captura-final.xml)

Los cambios quedan locales. El árbol también conserva `docs/ALVIDA-013.md` de la etapa anterior.
