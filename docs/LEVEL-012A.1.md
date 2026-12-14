# LEVEL-012A.1 — Validación y equilibrio de los 25 enemigos

Unity 6000.6.7f1 · `feature/alvida-boss` · Base `199b1d130490f76442219d42d29fccdbe42e0bf1`. Se tomó una copia local de todos los cambios pendientes antes de la validación. [Respaldo local](../Logs/LEVEL-012A.1/respaldo-previo/)

## Causa del desgaste

Se conservaron los 25 enemigos de LEVEL-012A y su progresión de **5 / 6 / 6 / 8**. La oleada inicial de tres espadachines comparte turnos. Las demás entradas siguen escalonadas. El problema observado combina daño acumulado temprano, recuperación de HP ligada a perder una vida y decisiones de la sonda que dejaban a Luffy cerca de un corpulento mientras seguía bloqueado por un especial. En el primer intento instrumentado, el corpulento de proa salió de Hit, inició AttackA y agotó la última vida durante Gatling. Luffy todavía tenía 20 PE al recibir ese golpe. [Traza inicial](../Logs/LEVEL-012A.1/intento-1/combate.tsv)

El segundo intento reservó los especiales largos para media distancia y usó guardia frontal antes de las ventanas activas. Pasó proa y llegó a 4/6 en bodegas. El golpe final se registró como bloqueado con 28,53 PE en el tramo final de ese intercambio. La guardia absorbe parte del daño cuerpo a cuerpo y permite reflejar proyectiles, pero los golpes bloqueados todavía consumen HP. Bazooka cuesta 50 PE, tiene 6 s de cooldown y la energía vuelve a 12 PE/s tras 1,25 s sin gasto. El intervalo de 3 s entre refuerzos ofrece una oportunidad para recuperar PE y tomar distancia. Al entrar en el siguiente tramo se lleva la vida anterior. [Segundo intento](../Logs/LEVEL-012A.1/intento-2/zonas.tsv) · [Traza de bodegas](../Logs/LEVEL-012A.1/intento-2/combate.tsv)

## Reacción y contraataque

La sonda escribió estados y HP de enemigos por fotograma de simulación, sin inyectar daño, cambiar posiciones o conceder invulnerabilidad. En la primera muestra se observaron 23 episodios de Hit/Knockback de espadachín, entre 0,12 y 0,26 s, con mediana de 0,12 s. Hubo 12 daños registrados durante un estado que siguió con el mismo Hit/Knockback. El corpulento tuvo 29 episodios, entre 0,08 y 0,20 s, con mediana de 0,14 s. En esa muestra no hubo daños repetidos visibles dentro de un mismo Hit de corpulento. Los episodios cuentan el tiempo hasta el siguiente estado observado, incluidos cortes por derribo o muerte.

El código admite daño durante Hit sin reiniciar la reacción del mismo tipo. Un golpe que derriba puede cambiar el estado. Los corpulentos aplican un multiplicador de reacción de 0,65 y ya pueden resistir el primer impacto ligero durante la anticipación, bajo sus condiciones actuales. La traza mostró que sí recuperan el control y atacan entre impactos de Gatling. Las interrupciones se contabilizan cuando un estado ofensivo pasa directamente a una reacción y no estiman por sí solas cuántos impactos llegaron a activarse. Se mantuvieron los tiempos y las ventanas de combate. [Muestra de reacciones](../Logs/LEVEL-012A.1/intento-1/reacciones.tsv)

## Recorrido y herramientas

El cuarto intento completó el recorrido desde Jugar usando entradas de teclado del Input System. La sonda también abrió la pausa, ajustó el volumen de 100 % a 95 % y reanudó. En combate retrocedió al oeste para separar el frente de la primera oleada con el terreno, tomó distancia durante los 3 s entre refuerzos, cerró con Pistol cuando convenía y reservó Bazooka para media distancia. Activó Gatling fuera del alcance inmediato para desbloquear Bazooka. No se cambiaron escenas, estadísticas, tiempos de aparición, IA ni jugabilidad. La mayor parte de la prueba usó un paso de captura de 0,01 s. El cierre narrativo se midió a velocidad normal.

| Zona | Derrotados (E/C/P) | HP | Vidas | PE | HP perdido | Pistol / Gatling / Bazooka | Ataques comunes iniciados / interrumpidos | Tiempo registrado |
| --- | --- | ---: | ---: | ---: | ---: | --- | --- | ---: |
| Interior inicial | 5 (3/2/0) | 18,55 | 3 | 50,00 | 81,45 | 1 / 1 / 11 | 16 / 0 | 76,05 s |
| Proa | 6 (3/2/1) | 68,95 | 2 | 27,04 | 49,60 | 5 / 0 / 14 | 19 / 1 | 93,39 s |
| Bodegas | 6 (3/2/1) | 6,62 | 2 | 26,08 | 62,33 | 4 / 0 / 14 | 20 / 0 | 92,50 s |
| Popa | 8 (4/2/2) | 51,40 | 1 | 6,24 | 55,22 | 6 / 0 / 16 | 21 / 1 | 108,44 s |
| Arena exterior | Alvida | 35,40 | 1 | 50,00 | 16,00 | 2 / 0 / 13 | El jefe se mide aparte | 78,28 s |

Los valores corresponden al último evento registrado en cada zona, antes de la regeneración posterior. Al cierre narrativo la energía volvió a 100. HP perdido suma las bajadas incluso si luego se recuperó HP al gastar una vida. El tiempo incluye diálogos o desplazamientos dentro del mismo tramo. Los especiales cuentan activaciones y los intentos ofensivos de los enemigos comunes cuentan entradas a estados de ataque. Esta medición incluye ataques sin impacto.

Se cruzaron las cuatro salidas con E tras derrotar a los 25 enemigos obligatorios. Se completaron las conversaciones de Coby, el espadachín, la reacción de Coby, el pistolero y Alvida. La jefa empezó en 750 HP, pasó por ambas fases y quedó vulnerable en 1 HP. Un Bazooka fuera de alcance falló y el siguiente produjo un único evento Defeated, seguido de Defeat_08 y el diálogo final de 3,20 s. Enter inició una partida limpia. [Registro de teclas y eventos](../Logs/LEVEL-012A.1/victory/recorrido-teclado.txt) · [Tabla de telemetría](../Logs/LEVEL-012A.1/victory/zonas.tsv) · [Captura del cierre](../Logs/LEVEL-012A.1/victory/27-fin-del-nivel.png)

El nuevo recorrido PlayMode D3D11 pasó 1/1. Las últimas suites completas de LEVEL-012A pasaron EditMode 164/164, PlayMode sin gráficos 171/171 y PlayMode D3D11 171/171. Se conservaron esos resultados al no haber cambios funcionales. Los 1.571 archivos del proyecto comparados coincidieron byte por byte entre el workspace, el proyecto de la ruta y la copia usada para compilar. [Resultado del recorrido](../Logs/LEVEL-012A.1/victory/Journey.xml) · [Suites completas](../Logs/LEVEL-012A/tests/) · [Comparación de fuentes](../Logs/LEVEL-012A.1/identidad-fuentes.txt)

## Vida, energía y propuesta

La victoria confirma que el recorrido es superable con el sistema de recuperación actual. El margen fue estrecho con 18,55 HP al salir del interior inicial y 6,62 HP al salir de bodegas. Las dos vidas se perdieron ante el primer corpulento de proa y ante el primer corpulento de popa. Conviene medir la experiencia de jugadores nuevos antes de ajustar el equilibrio general. Si esa prueba confirma que el desgaste temprano es excesivo, la primera opción sería una carne opcional de 20 HP, limitada al máximo de Luffy, en un contenedor rompible al terminar proa. No se justifica priorizar una joya de energía en esta muestra. El jugador pudo recuperar PE con los intervalos y la distancia. No se implementaron pickups ni cambios de aturdimiento.

## Candidata y estado de Git

Candidata Windows x64 en Builds/LEVEL-012A.1-RC-20261213-043720/One Piece 2D.exe. Unity terminó la compilación con código 0 y se verificaron el encabezado PE x64 y las seis escenas. [Ejecutable](../Builds/LEVEL-012A.1-RC-20261213-043720/One%20Piece%202D.exe) · [Comprobaciones de Windows](../Logs/LEVEL-012A.1/Windows-verificacion.txt) · [Registro de compilación](../Logs/LEVEL-012A.1/Windows-build.log)

El ejecutable inicializó Unity y D3D11 en una prueba oculta. La sesión no obtuvo una ventana visible y el proceso de la segunda prueba en modo batch no terminó dentro de 20 s. Queda pendiente la comprobación interactiva de esta candidata. La victoria registrada corresponde a PlayMode. El aviso previo de ComputeBuffer al salir sigue documentado en LEVEL-012A.

Se preservaron la modificación preexistente de `AlvidaCombatPreview.unity`, `organizationId`, el stash de Coby `94cc8cd` y las dos candidatas previas. Se mantuvieron rama y HEAD, sin commit ni push. [Manifiesto SHA-256](../Logs/LEVEL-012A.1/SHA256.txt)
