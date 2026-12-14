# ALVIDA-013 — Validación visual integral recuperada y completada

## Recuperación y alcance

Se retomó `feature/alvida-boss` en `8a29ec5ff4ba21af73f7b16f929f07318a98a005` con el árbol limpio y el stash de Coby `94cc8cd` intacto. Se revisaron los informes ALVIDA-011 y ALVIDA-012. La ejecución anterior dejó secuencias de Unity, sus registros por cuadro, GIF, una captura de Game View y cuatro pruebas visuales aprobadas. El informe aún no existía.

Se conservaron esos archivos y se completaron el GIF de Walk, la captura de los cinco cuadros de Stagger, la lámina de las ocho animaciones y la evidencia de Flip X. Un intento previo de Stagger registró `Walk_02` porque el Animator seguía activo. Se conservó ese resultado fallido como registro del método. La repetición muestreó el clip independiente durante 0,90 s en una instancia aislada con el Animator desactivado, comprobó los cinco cuadros y aprobó.

## Evidencia de Unity 6000.6.7f1

- **Game View.** Captura estática del editor abierto en `AlvidaCombatPreview`, con ambos personajes. Alvida se ve aproximadamente una vez y media más alta que Luffy en reposo. [Game View y escala](../Logs/ALVIDA-013/evidencia/GameView-escala.png)
- **Reproducción.** La cámara de Unity registró fotogramas sucesivos durante PlayMode, con un reloj de juego a 60 pasos/s y una captura cada dos pasos. Los GIF mantienen los intervalos registrados. El GIF del combate con Bazooka se redujo a unas 15 imágenes/s y mantuvo el tiempo transcurrido. Es evidencia de la ejecución del motor, sin grabación continua de la ventana Game View.
- **Láminas estáticas.** Son cuadros seleccionados de esas grabaciones. [Ocho animaciones](../Logs/ALVIDA-013/evidencia/lamina-ocho.png) · [Transiciones de ataques](../Logs/ALVIDA-013/evidencia/transiciones-ataques.png) · [Hit y Defeat](../Logs/ALVIDA-013/evidencia/transiciones-hit-defeat.png) · [Walk en ambas orientaciones](../Logs/ALVIDA-013/evidencia/Flip-X-Walk.png)

| Animación | Secuencia de Unity |
| --- | --- |
| Idle | [Ciclo de reposo](../Logs/ALVIDA-013/evidencia/Idle.gif) |
| Walk | [Idle → Walk, cambio de orientación y retorno a Idle](../Logs/ALVIDA-013/evidencia/Walk.gif) |
| Sweep | [Entrada desde Walk, barrido y recuperación](../Logs/ALVIDA-013/evidencia/Sweep.gif) |
| Smash | [Entrada desde Walk, impacto y recuperación](../Logs/ALVIDA-013/evidencia/Smash.gif) |
| Impact | [Entrada desde Walk, golpe y recuperación](../Logs/ALVIDA-013/evidencia/Impact.gif) |
| Hit | [Puñetazo real de Luffy, las cuatro poses y regreso a Idle](../Logs/ALVIDA-013/evidencia/Golpe-real.gif) |
| Stagger | [Clip aislado a su velocidad original](../Logs/ALVIDA-013/evidencia/Stagger.gif) |
| Defeat | [Ocho poses y permanencia final](../Logs/ALVIDA-013/evidencia/Defeat.gif) |

En las pruebas de ataque, el jefe ejecutó Sweep, Smash e Impact desde Walk y aplicó 16, 30 y 24 HP de daño, respectivamente. Tras cada ataque se observó Idle. El motor también reanudó Walk cuando Luffy seguía fuera de la distancia de parada. El golpe real bajó a Alvida de 750 a 742 HP y se registró `Idle → Hit_01–04 → Idle`. La prueba del remate preparó la salud para abreviar el encuentro y luego ejecutó los poderes de Luffy. El primer Bazooka dejó a Alvida Vulnerable con 1 HP y el siguiente impacto válido la derrotó. La pose `Defeat_08` se registró de 10,60 a 12,30 s en la línea de tiempo de esa grabación. [Fases](../Logs/ALVIDA-013/evidencia/Fases.gif) · [Secuencia con Bazooka](../Logs/ALVIDA-013/evidencia/Bazooka-Defeat.gif)

## Clasificación visual

La columna de visibilidad se refiere a las secuencias renderizadas a escala de juego y con sus tiempos registrados. El detalle del recorte se contrastó con las láminas y los informes anteriores. En las capturas no se identificó un defecto crítico que impida leer una acción.

| Animación | Problema | Gravedad | A velocidad real | Corrección recomendada | Prioridad |
| --- | --- | --- | --- | --- | --- |
| Idle | Sin defecto bloqueante en su propio ciclo. Sirve de referencia de escala, apoyo y agarre. | — | Ciclo legible | Conservar como referencia. | — |
| Walk | El apoyo alterna, con un margen fino sobre la cubierta similar al de Idle. | Menor | Discreto | Revisar contacto al integrar la cubierta definitiva. | Baja |
| Sweep | Al acabar el barrido cambia el agarre hacia Idle. Quedan filos del sombrero, el cabello y la maza. | Menor | El cambio de agarre se distingue. Los filos se ven mejor al ampliar. | Retocar la pose de salida y limpiar bordes localizados. | Baja |
| Smash | La postura se compacta y la maza pasa de redonda y baja a alargada al salir. Quedan halos de arco y polvo. | Moderado en la salida, menor en halos | Salto visible. Halos principalmente al ampliar. | Ajustar proporción y agarre de la pose de salida. Limpiar el efecto por separado. | Alta |
| Impact | Al salir del golpe cambia la escala aparente y se levanta el arma de forma abrupta. Quedan contornos claros y base recta del polvo. | Moderado en la salida, menor en el recorte | Cambio de silueta visible. Residuos finos al ampliar. | Retocar la última pose y el borde inferior del polvo en regiones concretas. | Media |
| Hit | `03 → 04` continúa hacia delante y arriba. En `04 → Idle` aún cambian la cabeza de la maza y la altura de hombro y puño. El solape con Luffy tapa parte del agarre en el puñetazo real. | Moderado | Se distingue el salto general. El solape limita la lectura fina de los dedos. | Unificar la forma del arma y acercar el agarre de la pose de salida a Idle. | Alta |
| Stagger | Base plana de la maza en `03–04` y agarre final distinto a Idle. | Moderado para futura integración | Base perceptible en el clip aislado. La transición jugable sigue fuera de alcance. | Retocar base y agarre antes de conectar el clip al combate. | Baja ahora |
| Defeat | La maza baja rápidamente de `05` a `06`. El cuerpo termina de asentarse en `07 → 08` y la pose se mantiene. Quedan filos claros. | Moderado para la maza, menor en el asentamiento y los filos | Se distingue la caída rápida. El apoyo final se lee en la grabación. Los filos se notan más al ampliar. | Suavizar la trayectoria de la maza. Conservar el apoyo de `08` y reevaluar el descenso antes de tocar `07`. | Media |

**Decisión de integración visual.** Idle, Walk y Sweep permiten continuar con el jefe en la escena de desarrollo. Defeat comunica la caída y conserva la pose final, con el recorrido de la maza aún pendiente de pulido. Antes de dar aprobación artística al jefe en el nivel principal, priorizar las salidas de Smash y Hit, y después Impact. Stagger queda evaluado como clip aislado y pendiente de pulido antes de cualquier activación jugable.

## Validación técnica y Git

- **Ejecuciones de ALVIDA-013:** 4/4 PlayMode instrumentadas para captura. La repetición aislada de Stagger aprobó 1/1 después de un intento de captura 0/1. [Registro visual](../Logs/ALVIDA-013/PlayMode-visual.xml) · [Primer intento aislado](../Logs/ALVIDA-013/PlayMode-aislado.xml) · [Stagger final](../Logs/ALVIDA-013/PlayMode-stagger-final.xml)
- **Resultados anteriores:** 150/150 EditMode y 154/154 PlayMode de ALVIDA-012E.1, verificados en GIT-016. Las suites completas no se repitieron para esta revisión de solo lectura.
- La instrumentación se ejecutó en la copia temporal. El árbol del proyecto conserva `Assets`, `Packages` y `ProjectSettings` idénticos al respaldo. Se conservan los 750 HP, las fases, los ataques, Hit, Defeat, el requisito de Bazooka y los sistemas de Luffy y Coby. En Git solo queda pendiente este informe nuevo, en `feature/alvida-boss`.
