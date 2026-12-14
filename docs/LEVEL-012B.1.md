# LEVEL-012B.1 — Aumento de potencia de los ataques especiales

Unity 6000.6.7f1. Rama `feature/alvida-boss`. Base `74ef27b2cedf8f2291c3c2c250131c2161e8d847`. Se conservaron las escenas y los recursos aprobados de LEVEL-012B.

## Daño definitivo

La vida inicial de los prefabs es de 85 HP para el espadachín, 320 HP para el corpulento y 100 HP para el pistolero. El corpulento determina el mínimo necesario para que un impacto de Pistol o Bazooka derrote a cualquier pirata común y para que una ráfaga completa de Gatling haga lo mismo.

| Poder | Daño a piratas comunes | Daño a Alvida | Coste | Recarga |
| --- | ---: | ---: | ---: | ---: |
| Pistol | 320 HP por impacto directo | 50 HP | 20 PE | 2 s |
| Gatling Gun | 40 HP por golpe, hasta 320 HP en ocho impactos | 10 HP por golpe, hasta 80 HP en ocho impactos | 35 PE | 4 s |
| Bazooka | 320 HP a cada pirata alcanzado por su área | 120 HP | 50 PE | 6 s |

La hitbox elige el daño cuando confirma un contacto válido y sigue enviando ese impacto por el sistema existente. Gatling vuelve a comprobar la hitbox en cada golpe. Contra el corpulento de 320 HP hacen falta los ocho; los piratas con menos vida pueden caer antes. Los blancos de entrenamiento conservan los valores de sus perfiles. El último golpe a Alvida sigue sujeto a su estado Vulnerable de 1 HP y al requisito de Bazooka. Alvida conserva 750 HP y las dos fases.

Se conservaron el orden de desbloqueo, el alcance, las reacciones al impacto, los ataques normales, el estado de Luffy, los 37 piratas y la IA de todos los enemigos. No se añadieron recursos de recuperación. [Verificación de escenas y recursos](../Logs/LEVEL-012B.1/geometria-protegida.txt)

## Recorrido y pruebas

El recorrido adaptado pasó **1/1 en D3D11** desde Jugar mediante teclas del Input System, con un paso de captura de 0,01 s para la sonda y el cierre narrativo a velocidad normal. No inyectó daño, salud ni posiciones. Se cruzaron las cuatro salidas con E, se verificaron los cinco diálogos y se derrotó a los 37 piratas. En la arena, los saltos permitieron separar a Luffy y Alvida entre cubiertas y reservar Bazooka hasta tener distancia y energía. Alvida pasó por ambas fases, quedó vulnerable en 1 HP y solo cayó con un Bazooka dentro del alcance. Se observó un único Defeated, Defeat_08, el diálogo de 3,20 s y el reinicio limpio con Enter. [Registro de teclas](../Logs/LEVEL-012B.1/victory-refined-adaptive-crossback-kite/recorrido-teclado.txt) · [XML](../Logs/LEVEL-012B.1/victory-refined-adaptive-crossback-kite/Journey.xml) · [Captura del cierre](../Logs/LEVEL-012B.1/victory-refined-adaptive-crossback-kite/27-fin-del-nivel.png)

| Zona | Derrotados | HP al último impacto u objetivo | Vidas | PE | Pistol / Gatling / Bazooka |
| --- | ---: | ---: | ---: | ---: | ---: |
| Bodega inferior | 8/8 | 88,00 | 3 | 29,92 | 6 / 1 / 2 |
| Habitación derecha | 8/8 | 5,20 | 3 | 8,92 | 4 / 0 / 3 |
| Habitación izquierda | 8/8 | 81,70 | 2 | 29,20 | 4 / 0 / 3 |
| Interior superior | 13/13 | 11,20 | 2 | 0,68 | 8 / 0 / 3 |
| Arena exterior | Alvida | 73,50 | 1 | 17,68 | 5 / 0 / 7 |

Los especiales cuentan activaciones, incluido un Bazooka deliberadamente fuera de alcance para comprobar que el jefe seguía vulnerable. El PE aumentó de forma natural durante los desplazamientos y las esperas. Al terminar el cierre se registraron 81,6 PE antes de reiniciar. [Telemetría por zona](../Logs/LEVEL-012B.1/victory-refined-adaptive-crossback-kite/zonas.tsv)

Los primeros recorridos también abatieron a los 37 piratas, pero fallaron en la arena. La presión a corta distancia agotaba la guardia y los especiales largos dejaban a Luffy expuesto. La victoria con el camino alternativo y el margen de 5,20 HP a la salida de la habitación derecha demuestran que sigue importando cómo se afrontan los grupos. Se documentó el desgaste y se conservaron las reglas de recuperación. [Intento a corta distancia](../Logs/LEVEL-012B.1/victory-refined-adaptive/recorrido-teclado.txt)

Las pruebas focalizadas pasaron 24/24. Los tres especiales se activaron por teclado contra los tres prefabs con sus HP completos y con un blanco fuera del área. Las pruebas de Alvida verificaron 50 HP con Pistol, ocho golpes de 10 HP con Gatling y 120 HP con un único Bazooka. [Resultados focalizados](../Logs/LEVEL-012B.1/especiales-final/Resultado.xml)

Suites completas ejecutadas sobre la versión final.

- EditMode **164/164**. [Resultado](../Logs/LEVEL-012B.1/tests-final/EditMode.xml)
- PlayMode sin gráficos **174/174**. [Resultado](../Logs/LEVEL-012B.1/tests-final/PlayMode.xml)
- PlayMode D3D11 **174/174**. [Resultado](../Logs/LEVEL-012B.1/tests-final/PlayMode-D3D11.xml)

## Candidata Windows y archivos protegidos

Candidata independiente `Builds/LEVEL-012B.1-RC-20261213-102756/One Piece 2D.exe`. Unity terminó con código 0. Se verificaron el encabezado PE x64, las seis escenas y la identidad de los cuatro archivos de combate usados en la compilación. El reproductor abrió su ventana con D3D11 y devolvió código 0 al cerrarla. [Ejecutable](../Builds/LEVEL-012B.1-RC-20261213-102756/One%20Piece%202D.exe) · [Verificación](../Logs/LEVEL-012B.1/Windows-verificacion.txt) · [Compilación](../Logs/LEVEL-012B.1/Windows-build-final.log)

La rama y HEAD siguen en la base indicada. Se preservaron las candidatas anteriores, `AlvidaCombatPreview.unity`, `organizationId` y el stash de Coby `94cc8cd`. No hubo commit ni push. [Estado de Git](../Logs/LEVEL-012B.1/git-final.txt) · [Manifiesto SHA-256](../Logs/LEVEL-012B.1/SHA256.txt)
