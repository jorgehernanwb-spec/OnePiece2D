# ALVIDA-014C — Pulido de Impact y Defeat

Rama `feature/alvida-boss`, base `8a29ec5ff4ba21af73f7b16f929f07318a98a005`. Se conservaron `Smash_08.png`, `Hit_04.png`, los informes ALVIDA-013, ALVIDA-014A y ALVIDA-014B y el stash de Coby `94cc8cd`. Los seis PNG de Impact y los ocho de Defeat se copiaron fuera de `Assets` antes de editar.

## Impact → Idle

Se revisaron los seis cuadros con Idle alineado al mismo origen de Unity. Impact tiene pivote (384, 37) en 768 × 512 e Idle (256, 37) en 512 × 512. Ambos usan 206 PPU. `Impact_05` mantiene ambos brazos sobre el golpe y el polvo oculta parte de las piernas. El salto principal se concentra en `Impact_06`: la maza redonda baja al otro lado del cuerpo justo antes de volver al agarre alto y diagonal de Idle. La diferencia de altura de cabeza, hombro y torso persiste con los pivotes alineados.

Se integró únicamente `Impact_06.png`. Se recompuso el antebrazo y el puño alrededor del mango, se adelantó la cabeza redonda y se recompuso el borde del abrigo que tapaba la maza anterior. Ambas botas mantienen su apoyo visible en la fila 474. `Impact_01`–`05`, incluidos el golpe y el polvo, se conservaron. El redibujo completo se descartó por cambiar cara y vestimenta. El primer empalme local también se descartó por los cortes que dejaba en el abrigo y la manga.

En la grabación de Unity el arma sube de frente hacia Idle y desaparece el cambio de lado. Persiste un cambio de forma entre las cabezas redonda y alargada y una diferencia de torso y hombros. Quedan residuos de recorte en el polvo y bordes claros heredados, fuera del alcance de esta corrección.

## Defeat_04 → Defeat_05 → Defeat_06

Los dos intervalos duran 0,24 s. Tomando centros aproximados en coordenadas del PNG, la maza pasaba de (537, 80) a (365, 146) y luego a (215, 430). Las distancias eran de unos 184 y 321 px. La diferencia principal era espacial, aunque el cambio de orientación cuando la maza toca la cubierta también influye en cómo se percibe.

Se integró únicamente `Defeat_05.png`. Se desplazó el centro a (342, 188), unos 23 px a la izquierda y 42 hacia abajo. Se conservó la escala y el giro que ya tenía el arma separada. Se recolocó la estela. La primera tentativa dejaba extremos claros sueltos y quedó fuera de `Assets`. Los tramos quedan en unos 223 y 273 px. No cambió ningún píxel visible previo del cuerpo a partir de la fila 229. La bota duplicada sigue corregida. En `06` se mantiene el contacto y en `07` y `08` se conservan la maza apoyada y el asentamiento final de espalda y cadera.

La captura del remate real muestra un descenso más repartido. La maza aún acelera hacia la cubierta y se acerca al sombrero en `05`. Queda por valorar si conviene repartir mejor el aterrizaje en el arte. No se cambiaron los intervalos ni la posición de la maza en la cubierta.

## Evidencia visual

Las grabaciones proceden de la cámara de Unity 6000.6.7f1 durante PlayMode, con los intervalos de captura conservados en los GIF. Las láminas son cuadros estáticos. Flip X se inspeccionó en las láminas y se verificó también mediante las pruebas funcionales.

- **Impact.** [Reproducción original en Unity](../Logs/ALVIDA-014C/comparaciones/Impact.gif) · [Reproducción corregida en Unity](../Logs/ALVIDA-014C/evidencia/Impact-Unity-candidato.gif) · [Empalme en cámara](../Logs/ALVIDA-014C/comparaciones/Impact-Unity-transicion.png) · [Antes y después con Flip X](../Logs/ALVIDA-014C/comparaciones/Impact-05-06-Idle.png) · [Seis cuadros sobre tres fondos](../Logs/ALVIDA-014C/comparaciones/Impact-antes-despues.png)
- **Defeat.** [Reproducción original en Unity](../Logs/ALVIDA-014C/comparaciones/Defeat.gif) · [Reproducción corregida en Unity](../Logs/ALVIDA-014C/evidencia/Defeat-Unity-candidato.gif) · [Caída en cámara](../Logs/ALVIDA-014C/comparaciones/Defeat-Unity-04-06.png) · [04–06 con Flip X](../Logs/ALVIDA-014C/comparaciones/Defeat-04-06.png) · [07–08 y apoyo con Flip X](../Logs/ALVIDA-014C/comparaciones/Defeat-07-08.png) · [Apoyo renderizado en Unity](../Logs/ALVIDA-014C/comparaciones/Defeat-Unity-apoyo.png)

## Pruebas y Git

Las pruebas de captura aprobaron 2/2 e incluyeron Impact con 24 HP de daño y el remate real con Bazooka. Con los PNG verificados por SHA-256, las suites completas aprobaron **150/150 EditMode** y **154/154 PlayMode**. Se comprobaron regreso a Idle, Flip X, inmovilidad y permanencia tras Defeat y las regresiones de Hit y Smash. Se conservan 768 × 512, 206 PPU, pivote (384, 37), 1,43 s para Impact y 1,68 s para Defeat, además del Animator, el código y las mecánicas. [EditMode](../Logs/ALVIDA-014C/EditMode.xml) · [PlayMode](../Logs/ALVIDA-014C/PlayMode.xml) · [Capturas](../Logs/ALVIDA-014C/captura-candidato.xml)

Los cambios nuevos quedan locales y se limitan a los dos PNG y a este informe, junto a los cambios anteriores de Hit, Smash y documentación.

## Pendientes conservados en GIT-017

- **Smash.** Diferencias de proporciones y forma de la cabeza de la maza al entrar en Idle. Persiste un halo fino cerca de las botas. [ALVIDA-014A](ALVIDA-014A.md)
- **Hit.** Elevación perceptible en `03 → 04` y diferencias de maza y hombro al volver a Idle. [ALVIDA-014B](ALVIDA-014B.md)
- **Impact.** Cambio residual de silueta y proporciones hacia Idle, con residuos finos de recorte en el polvo.
- **Defeat.** Aceleración al aterrizar, cercanía de la maza al sombrero en `05` y revisión artística final de la caída.
- **Stagger, Sweep y otras animaciones.** Se conserva el inventario de defectos secundarios, incluidos la base de la maza y el agarre de Stagger, los filos y el agarre de Sweep y el margen fino de apoyo de Walk. [ALVIDA-013](ALVIDA-013.md)
