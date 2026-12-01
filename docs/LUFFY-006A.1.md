# LUFFY-006A.1 — Agresividad y resistencia del espadachín

## Diagnóstico previo

Reproduje el corte y su cancelación en `PrototypeMovement` con el prefab anterior, en una copia temporal de Unity 6000.6.7f1. En pasos de física, el ataque abrió la hitbox a los **0,22 s**, la mantuvo activa **0,20 s** y terminó a los **0,62 s**. El siguiente corte empezó **0,70 s** después. La configuración nominal era de 0,20 s de preparación y 0,60 s de clip.

Un J que conectó a los **0,14 s** del segundo corte aplicó 8 de daño, cambió el estado a Hit y dejó el contador de atacantes activos en cero. Tras J y K, el siguiente intento empezó **1,32 s** después del inicio del corte cancelado. El coordinador liberaba el turno correctamente. La espera del espadachín se prolongaba porque el inicio del corte ya había reservado la duración completa y su recuperación, aunque el golpe nunca llegara a activarse.

Con apoyo, visión y Luffy dentro de 1,13 unidades horizontales y 0,65 verticales, la IA comprueba cada paso de física si puede adquirir el turno. Los golpes adicionales durante Hit seguían causando daño sin reiniciar el estado. Al concluir Hit o Knockback, la decisión quedaba para el paso siguiente. La vulnerabilidad principal aparecía al iniciar otro corte y volver a exponer toda su preparación a una interrupción por J.

## Parámetros del espadachín

| Parámetro | Anterior | Actual |
| --- | ---: | ---: |
| Preparación | 0,20 s | 0,16 s |
| Ventana de impacto | 0,20–0,40 s | 0,16–0,36 s |
| Duración del clip | 0,60 s | 0,56 s |
| Recuperación tras completar el clip | 0,70 s | 0,56 s |
| Espera propia tras cancelar antes del impacto | Hasta completar la espera original del corte | 0,32 s desde la interrupción |
| Resistencia a un golpe leve | — | 0,08 s finales de preparación, hasta 8 de daño |
| Daño del sable | 18 | 18 |
| Atacantes activos e intervalo entre turnos | 1 y 0,22 s | 1 y 0,22 s |

Se acortaron los dos primeros fotogramas del corte. Los fotogramas de impacto y el tramo posterior conservan su duración. Tras una interrupción que ocurre una vez iniciada la ventana activa, se conserva la espera del corte completo. Al concluir Hit o Knockback, la IA vuelve a evaluar en el mismo paso de física.

Cada corte puede resistir un solo Stagger leve durante la segunda mitad de la preparación. El espadachín recibe todo el daño y muestra un tinte breve de impacto. Un J en la primera mitad, un segundo golpe leve en la misma preparación, K, Knockback y los derribos válidos conservan su capacidad de cancelar el corte. El corpulento puede resistir un golpe leve durante toda su preparación y conserva su recuperación de tambaleo más corta.

## Archivos modificados

| Archivo bajo `Assets/_Game` | Cambio |
| --- | --- |
| `Scripts/Enemies/PirateSwordsman.cs` | Reacción al impacto durante un corte y decisión inmediata al salir de Hit o Knockback. |
| `Scripts/Enemies/SwordsmanSword.cs` | Duración, recuperación, ventana de resistencia y espera tras cancelar una preparación. |
| `Scripts/Enemies/SwordsmanPresentation.cs` | Tinte de impacto mientras el corte continúa. |
| `Prefabs/PirateSwordsman.prefab` | Parámetros del sable en el Inspector. |
| `Animations/PirateSwordsman/Attack.anim` | Tiempos de los fotogramas de preparación y sincronización del impacto. |
| `Tests/EditMode/SwordsmanRulesTests.cs`, `Tests/PlayMode/LuffyMovementTests.cs` | Pruebas de la ventana activa, cadencia, resistencia limitada e intercambio de turno tras una interrupción. |

## Resultados

Unity 6000.6.7f1 ejecutó las suites completas en una copia temporal. **91/91 EditMode y 73/73 PlayMode**. Se verificaron los fotogramas activos del clip, la recuperación normal y tras cancelar, el J real durante la segunda mitad de la preparación, el límite de un golpe resistido y el turno del aliado después de una interrupción fuerte. Pasaron las regresiones de combos, derribo, defensa frontal, fuego amigo, coordinación con tres espadachines, persistencia y PirateBrawler.

## Comprobación manual en Game View

1. En `PrototypeMovement`, cruza el primer hueco y atrae a un espadachín hacia el borde izquierdo de la cubierta central. Entra en alcance, retrocede al ver la preparación y vuelve a entrar durante la recuperación. Repite con Shift para comprobar el bloqueo frontal.
2. Prueba J en distintos momentos de la preparación. Al principio debería cancelar el corte. Cerca del impacto, un primer J debería mostrar el tinte y dejar salir el corte. Usa K, un remate fuerte o el barrido para comprobar que siguen interrumpiendo.
3. Repite contra dos y tres espadachines. Interrumpe al atacante con K y observa el turno del siguiente. Alterna bloqueo, cambio de lado y contraataques durante su recuperación.

La dificultad y la lectura visual del corte quedan pendientes de revisión manual.
