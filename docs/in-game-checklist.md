# Lista de comprobación en el juego (Job Multiplier 0.1.6)

Ninguno de estos puntos se ha probado todavía en partida. Hacer en el orden indicado: primero lo que no cambia nada, después servicios, empresas, Change Company y, por último, la desinstalación.

## 0. Antes de empezar

- [ ] **Haz una copia de la partida** (guardado aparte, en otro nombre). Todas las pruebas se hacen sobre la copia.
- [ ] Cierra el juego antes de borrar nada de `LocalLow` o de la carpeta de mods. No borres nada mientras el juego esté abierto.
- [ ] Anota la versión de la partida y si Realistic Workplaces and Households está activado (debe estar desactivado para estas pruebas).

## 1. Solo lectura (no debe cambiar nada en la ciudad)

Hecho en las versiones 0.1.0 a 0.1.2.

- [ ] Carga la copia. En `Logs/JobMultiplier.log` aparece la versión y las opciones al cargar.
- [ ] Bloque "City classification (read-only)": unas 28 líneas de servicios, 18 + 10 + 1 de industria, 16 de comercio y 4 de oficinas. Los totales de empresas no son todos cero.
- [ ] Compara algunos elementos con el panel de puestos del juego (Workplaces): por ejemplo industria de alimentos, un nivel de colegio y paradas de bus. Anota la diferencia si la hay.
- [ ] La lista de servicios sin clasificar es corta. Anota el nombre de cada prefab que aparezca.
- [ ] Bloque "City statistics (read-only)": tres líneas de ciudad y una por elemento. Con la ciudad grande, la línea "City statistics scanned in X ms" indica el coste de un escaneo.
- [ ] Compara ciudad: jobs before cerca del total de empleos del juego; occupied cerca del total de empleados; parados cerca del dato de desempleo del juego; vacantes = empleos − ocupados.
- [ ] Un colegio: su tope debe moverse con su matrícula. Un edificio con mejora instalada: su tope debe coincidir con el panel del juego.
- [ ] Abre la ventana con el botón de la esquina superior izquierda (icono de industria). Aparecen las cifras y no hay errores en el log.
- [ ] Escribe 150 en una categoría y en un elemento: el valor se redondea al paso de 5 (127 pasa a 125). La columna multiplicada cambia y los elementos heredados siguen a la categoría.
- [ ] Pulsa ↺ en un elemento personalizado: vuelve a heredar. **Restore vanilla** pone todo al 100 %. Cerrar la ventana descarta los cambios pendientes.
- [ ] El botón **Apply** está desactivado y la ciudad no cambia.
- [ ] En servicios no aparece la columna "Fixed (CC)".
- [ ] (Opcional, solo en otra copia) Con Realistic Workplaces and Households activado: el log avisa, la ventana dice que está deshabilitado, Apply está desactivado y el mod no escribe nada.

## 2. Servicios

Hecho en la versión 0.1.3.

- [ ] Log al cargar: "Service multiplier applied on load: N prefabs and M buildings changed, services category 100%". En una partida nueva sin factores, prefabs changed debe ser 0.
- [ ] Pon Services a 150 % y pulsa **Apply**. El log muestra la línea "after a change" con prefabs y edificios cambiados.
- [ ] Un colegio con pocos alumnos y un servicio normal mantienen el número esperado (en el colegio, interpolado según alumnos).
- [ ] Guarda, carga de nuevo: los mismos factores y los mismos números.
- [ ] Carga otra partida en la misma sesión: debe tener sus propios factores, no los de la anterior.
- [ ] **Restore vanilla**: todos los servicios vuelven a sus números originales de golpe.
- [ ] Industria, comercio y oficinas: Apply está desactivado y el texto dice solo previsualización; la ciudad no cambia.
- [ ] Sube un factor en un servicio con trabajadores: no debe haber una caída repentina de eficiencia (periodo de gracia).
- [ ] Revisa el log: no debe haber excepciones del mod.

## 3. Empresas (multiplicador de empresas)

Hecho en la versión 0.1.4.

- [ ] Log al cargar: "Company multiplier applied: ..." con pinned 0 y restored 0 en una ciudad neutra; "prefabs with a factor 0".
- [ ] Anota el número de empresas y de quiebras antes de subir el factor.
- [ ] Industria a 150 %, **Apply**. El log muestra pinned > 0 y empleos después > antes.
- [ ] Revisa una fábrica en su panel de puestos: el número sube y se mantiene varios días de juego, sin oscilar. No hay despidos en bucle.
- [ ] Almacén con capacidad pequeña: sus puestos no bajan con un factor por encima de 100 %. Comprueba que tiene empleados; si no los tiene, anótalo.
- [ ] Mueve una empresa fijada (o espera una mudanza): su número es tope × factor, no un valor multiplicado sobre el anterior.
- [ ] Sube de nivel un edificio: el número es tope × factor, sin acumular.
- [ ] Sube un factor en una empresa con trabajadores: sin caída brusca de eficiencia.
- [ ] Anota de nuevo empresas y quiebras después de unos días de juego.
- [ ] Guarda y carga: mismos factores y números. Carga una partida guardada con la versión 0.1.3: los servicios siguen aplicados y las empresas están al 100 %.
- [ ] **Restore vanilla**: log "restored N"; las empresas vuelven a sus valores originales al momento.
- [ ] Revisa el log: no debe haber excepciones del mod.

## 4. Change Company

Hecho en la versión 0.1.5.

- [ ] Pon una empresa a un valor fijo con Change Company. Log: "overridden by Change Company N". Su número no cambia con el factor.
- [ ] Quita el valor fijo (reset). Log: "fixed by Change Company" vuelve a 0. Su número es tope × factor (no el valor del jugador × factor). Anota el valor que muestra el juego tras el reset.
- [ ] Sustituye una empresa por otra con Change Company, con la opción activada y desactivada. Su número no crece en cada sustitución.
- [ ] Pausa el juego, pulsa **Apply** con un factor y comprueba que las empresas cambian sin reanudar. Después **Restore vanilla** también con el juego en pausa.
- [ ] Con el log detallado activado ("Verbose log"), anota qué elementos aparecen en "Company above max before pinning" (almacenes, comercio, etc.).
- [ ] Revisa el log: no debe haber excepciones del mod. Si `CompanyPrefabKeys` no reconoce un prefab, aparece como "unclassified": anótalo.

## 5. Desinstalación (al final, siempre sobre la copia)

- [ ] Pulsa **Restore vanilla** y guarda la partida. Log "restored N" y servicios y empresas en su valor original.
- [ ] Cierra el juego, quita el mod y carga la partida. Debe cargar sin errores.
- [ ] Revisa si el juego muestra error por componentes del mod. Si lo muestra, anótalo: no está confirmado si la partida carga sin el mod (no se ha podido comprobar en el código descompilado).
- [ ] (Opcional) Reinstala el mod en la misma copia, sin haber pulsado Restore vanilla antes, y comprueba qué pasa: el log y los números de empresas multiplicadas se anotan tal cual. Con Restore vanilla hecho antes, los números deben ser los originales.

## Qué anotar si algo falla

- Versión del mod (0.1.6), versión del juego y si había otros mods (en especial Change Company).
- El archivo `Logs/JobMultiplier.log` completo.
- Captura de la ventana y del panel de puestos de la empresa o servicio afectado.
