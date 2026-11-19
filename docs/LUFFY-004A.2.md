# LUFFY-004A.2 — Salto de combate y patada aérea elástica

## 1. Diagnóstico

Se verificaron el Animator, las curvas de Jump, Fall y AirKick, las referencias de LUFFY-004A.1 y la escala en la escena. El defecto de tamaño era de silueta. Durante Jump y Fall en combate se ocultaban los sprites de exploración con sombrero en la cabeza y se mostraban AirKickExtended 01 y 02. A 192 PPU y escala 1, esas poses recogidas medían **219 y 214 píxeles visibles**, frente a **320–328** de CombatIdle. El cambio no procedía del Rigidbody, de un escalado del Animator ni de una escala global aplicada por código.

AirKickExtended 04 ya dibujaba una pierna hacia abajo, pero su longitud era fija. La suela terminaba en la fila 52 del lienzo y la caja del ataque se calculaba con un desplazamiento fijo. La distancia al suelo no participaba en ninguno de los dos cálculos.

## 2. Cambios

| Archivo | Cambio |
| --- | --- |
| `Assets/_Game/Scripts/Combat/ElasticAirKick.cs` | Calcula el contacto más próximo mediante BoxCast 2D y comparte el punto del pie con la caja de impacto. |
| `Assets/_Game/Scripts/Player/ElasticKickPresentation.cs` | Recorta el torso, el tramo elástico y el pie desde el fotograma existente. El torso se dibuja a escala 1 y solo varía la longitud de la pierna. |
| `Assets/_Game/Scripts/Combat/AttackHitbox.cs` | Admite una caja dinámica para AirKick y conserva la consulta normal y la exclusión de impactos repetidos. |
| `Assets/_Game/Scripts/Combat/LuffyCombat.cs` | Muestrea la extensión durante el ataque aéreo y la limpia al acabar o reaparecer. |
| `Assets/_Game/Scripts/Player/LuffyAnimation.cs`, `HatSpritePresentation.cs` | Coordinan las capas de la patada y las poses de combate. |
| `Assets/_Game/Scenes/PrototypeMovement.unity` | Enlaza los componentes y usa CombatWalk 02 y 06 como poses provisionales de ascenso y descenso. |
| `Assets/_Game/Tests/EditMode/NormalCombatTests.cs`, `Assets/_Game/Tests/PlayMode/LuffyMovementTests.cs` | Verifican tamaño, poses de sombrero atrás, alcance, obstáculos, sincronización y recuperación. |

Los dos scripts nuevos tienen sus `.meta`. Se conservaron los PNG, el Animator Controller, los clips y sus GUID. Las poses de ascenso y caída se dibujan con el sombrero atrás y sin modificar las proporciones de los sprites. Se conserva la espera de 2,5 s del sombrero y el comportamiento de los demás ataques.

## 3. Extensión e impacto

- La preparación y la recuperación usan los fotogramas existentes. La extensión elástica ocupa el cuarto fotograma, entre el **60 % y 80 %** del ataque.
- **Maximum Reach** de `ElasticAirKick` limita la distancia desde el inicio del tramo elástico a **1,85 unidades** por defecto. **Surface Layers** permite seleccionar superficies sólidas. La consulta excluye triggers y los colliders del jugador, y se detiene en el primer sólido de la trayectoria vertical.
- Cuando la superficie queda dentro del alcance, la suela termina a su altura. Con una superficie lejana o sin contacto, la extensión se limita al máximo. La caja de daño comienza en la misma altura de la suela y se refleja con la orientación del ataque. Se conserva la deduplicación por receptor y el límite de una patada por periodo en el aire.
- Se mantuvieron velocidad, salto, gravedad, collider, plataformas, cámara y reaparición.

## 4. Límites visuales pendientes

CombatWalk 02 y 06 mantienen una silueta cercana a CombatIdle, pero se dibujaron para caminar. Son poses provisionales de ascenso y descenso. Se necesitan dibujos aéreos específicos con sombrero atrás para mejorar la lectura del movimiento. El tramo elástico reutiliza el dibujo original y se alarga en un solo eje. Conviene revisar la unión con el pie y el contorno al máximo alcance en la vista Game.

## 5. Validación manual

1. Abre `PrototypeMovement` y pulsa **Play**. Ataca con J, luego salta inmediatamente con Espacio. Compara la silueta con CombatIdle y confirma que el sombrero siga atrás durante ascenso y descenso.
2. Salta junto al objetivo y pulsa **K**. Repite cerca de la cubierta, cerca del ápice y sobre un hueco. En las dos primeras posiciones, comprueba si el pie alcanza la superficie dentro de 1,85 unidades. Sobre el hueco, la pierna debe detenerse a su alcance máximo.
3. Pruébalo sobre una plataforma con otra superficie más abajo. La extensión debe detenerse en la primera superficie sólida.
4. Repite mirando en el otro sentido. Coloca al objetivo bajo el pie y luego más adelante. Comprueba que el golpe dependa de la posición del pie, que se recupere la pierna y que **K** vuelva a estar disponible al aterrizar.

## 6. Resultados

- Unity 6000.6.7f1 ejecutó las suites completas en una copia temporal con los archivos entregados. **54/54 EditMode y 28/28 PlayMode**, sin errores C#.
- Se comprobaron la altura visible de las nuevas poses, el sombrero atrás con escala 1 durante ascenso y caída, la detección del sólido más cercano, dos distancias al suelo y el límite máximo sin contacto. También se comprobó el reflejo, la alineación de la suela con la caja, el torso a escala 1, la recuperación, el impacto único y el rearme al aterrizar. Pasaron las regresiones anteriores.
- Las pruebas verifican geometría y estado del juego. La apariencia del recorte y la fluidez de las poses quedan pendientes de revisión interactiva.
