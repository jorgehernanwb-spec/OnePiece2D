# ALVIDA-014B — Transición Hit → Idle

Se trabajó en `feature/alvida-boss` sobre `8a29ec5ff4ba21af73f7b16f929f07318a98a005`. Se verificó la integridad del PNG local de Smash, de los informes ALVIDA-013 y ALVIDA-014A y del stash de Coby `94cc8cd`. El material inicial y los candidatos se guardaron antes de sustituir el sprite.

## Diagnóstico

Hit e Idle se compararon colocando el pivote en el mismo origen de Unity, a 206 PPU. Hit usa 768 × 512 y pivote (384, 37). Idle usa 512 × 512 y pivote (256, 37). La diferencia de proporciones del torso, la cabeza y el hombro sigue visible con esa alineación.

Al finalizar `Hit_04`, el mango previo quedaba casi horizontal. El puño estaba cerca de (383, 321) y la cabeza redonda de la maza cerca de (488, 323), en coordenadas de imagen desde arriba. En Idle, alineado al mismo origen, el puño queda cerca de (361, 265) y la cabeza alargada cerca de (530, 170). La diferencia de volumen longitudinal, perfil de las púas y arranque de la cabeza se mantiene al comparar Hit y Smash con Sweep e Idle. La rotación explica parte del contorno proyectado, pero las referencias muestran dos diseños.

## Cambio integrado

Se modificó exclusivamente `Assets/_Game/Art/Characters/Alvida/ALVIDA-011/Hit/Hit_04.png`. Se elevó el antebrazo, se volvió a dibujar el puño cerrado sobre el mango y se inclinó el arma hacia la diagonal de Idle. El puño queda cerca de (404, 282) y la cabeza ovalada completa cerca de (559, 242). Se recompuso el área que tapaba la cabeza anterior usando el torso del mismo cuadro antes de la recolocación de ALVIDA-012D.4. Se conservó el dibujo original de las botas y la fila de apoyo 474. `Hit_01`–`03` se mantienen byte a byte.

El redibujo completo se descartó porque cambiaba los rasgos y la ropa. La primera composición localizada también se descartó porque dejaba una costura recta en el pantalón. Ambas versiones permanecen fuera de `Assets`.

En el puñetazo real de Luffy se ve que el agarre final alcanza antes la altura y dirección de reposo. La subida se hace más visible en `03 → 04`. La cabeza intermedia se lee algo más pequeña que la de `03` y Luffy ocluye una parte del arma en la toma del golpe. Persisten el cambio de cabeza ovalada a alargada y la diferencia de altura del hombro al recuperar Idle. La aprobación artística sigue abierta.

Para normalizar el arma más adelante, conviene aprobar un perfil lateral y uno en escorzo con el mismo largo de mango, contorno de la cabeza y patrón de púas. Esas referencias permitirían retocar las poses de salida sin perder la lectura de los ataques.

## Evidencia

- [GIF original](../Logs/ALVIDA-014B/comparaciones/Hit-Idle-original.gif) y [GIF del PNG integrado](../Logs/ALVIDA-014B/comparaciones/Hit-Idle-candidato.gif), con cuatro cuadros a 0,15 s y una pausa comparativa en Idle.
- [Hit_03 → Hit_04 → Idle y Flip X](../Logs/ALVIDA-014B/comparaciones/03-04-Idle.png), [superposición de siluetas](../Logs/ALVIDA-014B/comparaciones/siluetas.png) y [referencias del arma con pivotes alineados](../Logs/ALVIDA-014B/comparaciones/armas-alineadas.png).
- [Golpe real en Unity](../Logs/ALVIDA-014B/evidencia/Hit-Unity-candidato.gif) y [cuadros comparados](../Logs/ALVIDA-014B/comparaciones/Unity-transicion.png). Se capturó la cámara de `AlvidaCombatPreview` durante PlayMode por lotes. La evidencia dinámica procede de la cámara, sin grabación directa de la ventana Game View.

## Unity y Git

La prueba visual aislada del golpe real aprobó 1/1. Con los PNG de Hit y Smash verificados por SHA-256, las suites completas aprobaron **150/150 EditMode** y **154/154 PlayMode**. Se verificaron el retorno a Idle, Flip X, la prioridad de los estados de combate, los 750 HP, el remate real con Bazooka y la prueba de Smash de 30 HP. [EditMode](../Logs/ALVIDA-014B/EditMode.xml) · [PlayMode](../Logs/ALVIDA-014B/PlayMode.xml) · [Captura aislada](../Logs/ALVIDA-014B/captura-candidato.xml)

Hit conserva cuatro cuadros, 0,60 s, reproducción sin bucle, 768 × 512, 206 PPU y pivote (384, 37). No se editaron el Animator, los clips ni el código. Los cambios quedan locales.
