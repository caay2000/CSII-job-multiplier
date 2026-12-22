# Lista de comprobación en el juego (Job Multiplier 0.1.6)

Ninguno de estos puntos se ha probado todavía en partida. Hacer en el orden indicado: primero lo que no cambia nada, después servicios, empresas, Change Company y, por último, la desinstalación.

## 0. Antes de empezar

- [ ] Cierra el juego antes de instalar. Instalación: `dotnet build JobMultiplier/JobMultiplier.csproj -p:Deploy=true` (sin `-p:Deploy=true` no se copia nada).
- [ ] **Haz una copia de la partida** antes de cargarla por primera vez con el mod. Guarda el original aparte y no lo sobrescribas nunca.
- [ ] Todas las pruebas se hacen sobre la copia. Cada vez que cargues otra partida, carga también una copia de ella.
- [ ] No borres nada de `LocalLow` ni de la carpeta de mods mientras el juego esté abierto.
- [ ] Anota la versión del juego y si Realistic Workplaces and Households está activado. Para estas pruebas debe estar desactivado.

## 1. Solo lectura (no debe cambiar nada en la ciudad)

Implementado en las versiones 0.1.0 a 0.1.2.

- [ ] Carga la copia. En `Logs/JobMultiplier.log` aparece la versión y las opciones al cargar.
- [ ] Bloque "City statistics (read-only), one line per catalogue item:": líneas de servicios, industria, comercio y oficinas, y las líneas de ciudad. Los totales de empresas no son todos cero.
- [ ] Compara algunos elementos con el panel de puestos del juego (Workplaces): por ejemplo industria de alimentos, un nivel de colegio y paradas de bus. Anota la diferencia si la hay.
- [ ] La lista de servicios sin clasificar es corta. Anota el nombre de cada prefab que aparezca.
- [ ] La línea "City statistics scanned in X ms" indica el coste de un escaneo en una ciudad grande.
- [ ] Compara la ciudad: jobs before cerca del total de empleos del juego; occupied cerca del total de empleados; parados cerca del dato de desempleo del juego; vacantes = empleos − ocupados.
- [ ] Un colegio: su tope debe moverse con su matrícula. Un edificio con mejora instalada: su tope debe coincidir con el panel del juego.
- [ ] Abre la ventana con el botón de la esquina superior izquierda (icono de industria). Aparecen las cifras y no hay errores en el log.
- [ ] Escribe 150 en una categoría y en un elemento: el valor se redondea al paso de 5 (127 pasa a 125). La columna multiplicada cambia y los elementos heredados siguen a la categoría.
- [ ] Pulsa **Reset** en un elemento personalizado: vuelve a heredar de su categoría. **Restore vanilla** pone todo al 100 %. Cerrar la ventana descarta los cambios pendientes.
- [ ] No pulses **Apply** en esta fase. Sin cambios pendientes el botón está desactivado, y la ciudad no cambia.
- [ ] En servicios no aparece la columna "Fixed (CC)".
- [ ] (Opcional, solo en otra copia) Con Realistic Workplaces and Households activado: el log avisa, la ventana dice que está deshabilitado, Apply está desactivado y el mod no escribe nada.

## 2. Servicios

Implementado en la versión 0.1.3.

- [ ] Log al cargar: "Service multiplier applied on load: prefabs changed N, upgrade prefabs treated U, buildings changed M, skipped S, services category 100%". En una partida sin factores, prefabs changed y buildings changed deben ser 0.
- [ ] Pon Services a 150 % y pulsa **Apply**. El log muestra la línea "Service multiplier applied after a change: ..." con prefabs y edificios cambiados.
- [ ] Un colegio con pocos alumnos y un servicio normal mantienen el número esperado (en el colegio, interpolado según alumnos).
- [ ] Guarda, carga de nuevo: los mismos factores y los mismos números.
- [ ] Carga otra partida (una copia) en la misma sesión: debe tener sus propios factores, no los de la anterior.
- [ ] **Restore vanilla**: todos los servicios vuelven a sus números originales de golpe.
- [ ] Sube un factor en un servicio con trabajadores: no debe haber una caída repentina de eficiencia (periodo de gracia).
- [ ] Revisa el log: no debe haber excepciones del mod.

## 3. Empresas (multiplicador de empresas)

Implementado en la versión 0.1.4.

- [ ] Log al cargar: "Company multiplier applied: ..." con pinned 0 y restored 0 en una ciudad neutra, y "prefabs with a factor 0".
- [ ] Anota el número de empresas y de quiebras antes de subir el factor.
- [ ] Pon Industry a 150 % y pulsa **Apply**. El log muestra pinned > 0 y total jobs after > total jobs before.
- [ ] Revisa una fábrica en su panel de puestos: el número sube y se mantiene varios días de juego, sin oscilar. No hay despidos en bucle.
- [ ] Almacén con capacidad pequeña: sus puestos no bajan con un factor por encima de 100 %. Comprueba que tiene empleados; si no los tiene, anótalo.
- [ ] Mueve una empresa fijada (o espera una mudanza): su número es tope × factor, no un valor multiplicado sobre el anterior.
- [ ] Sube de nivel un edificio: el número es tope × factor, sin acumular.
- [ ] Sube un factor en una empresa con trabajadores: sin caída brusca de eficiencia.
- [ ] Vigila las empresas hinchadas: quiebras o empresas que se marchan. Anota las cifras de empresas y quiebras tras unos días de juego.
- [ ] Vigila el gasto de la ciudad (los sueldos de servicios) y el paro: anota si baja.
- [ ] Baja un factor: el juego despide a los trabajadores que sobran. Anótalo.
- [ ] Guarda y carga: mismos factores y números.
- [ ] (Si tienes una partida guardada con la versión 0.1.3) Cárgala: los servicios siguen aplicados y las empresas están al 100 %.
- [ ] **Restore vanilla**: log "restored N"; las empresas vuelven a sus valores originales al momento.
- [ ] Revisa el log: no debe haber excepciones del mod.

## 4. Change Company

Implementado en la versión 0.1.5. Antes de probar Change Company, aplica un factor de empresas (por ejemplo Industry a 150 % con **Apply**). Sin factor no hay nada que comparar.

- [ ] Pon una empresa a un valor fijo con Change Company. Log: "overridden by Change Company N". Su número no cambia con el factor.
- [ ] Quita el valor fijo (reset). El log con "fixed by Change Company N" vuelve a 0 solo si no queda ninguna empresa con valor fijo de Change Company. Su número es tope × factor (no el valor del jugador × factor). Anota el valor que muestra el juego tras el reset. El texto "fixed by Change Company" aparece en la carga, al pulsar Apply y al pulsar Restore vanilla.
- [ ] Sustituye una empresa por otra con Change Company, con la opción activada y desactivada. Su número no crece en cada sustitución.
- [ ] Pausa el juego, pulsa **Apply** con un factor y comprueba que las empresas cambian sin reanudar. Después pulsa **Restore vanilla** también con el juego en pausa.
- [ ] Con "Verbose log" activado, anota qué elementos aparecen en "Company above max before pinning" (almacenes, comercio, etc.).
- [ ] Revisa el log: no debe haber excepciones del mod. Si `CompanyPrefabKeys` no reconoce un prefab, aparece como "unclassified": anótalo.

## 5. Desinstalación (al final, siempre sobre una copia)

- [ ] Desactiva Realistic Workplaces and Households si está cargado (con él cargado el mod no escribe nada).
- [ ] Pulsa **Restore vanilla** y guarda la partida. Log "restored N" y servicios y empresas en su valor original. Hazlo en cada ciudad donde usaste el mod.
- [ ] Cierra el juego, quita el mod y carga la partida. Debe cargar sin errores.
- [ ] Revisa si el juego muestra errores por componentes del mod. Si los muestra, anótalos: no está confirmado si la partida carga sin el mod (no se ha podido comprobar en el código descompilado).
- [ ] (Opcional, solo en una copia descartable) Reinstala el mod sin haber pulsado Restore vanilla antes y comprueba qué pasa: los números de empresas pueden multiplicarse otra vez. Anota las cifras. Con Restore vanilla hecho antes, los números deben ser los originales.

## Qué anotar si algo falla

- Versión del mod (0.1.6), versión del juego y si había otros mods (en especial Change Company).
- El archivo `Logs/JobMultiplier.log` completo.
- Captura de la ventana y del panel de puestos de la empresa o servicio afectado.
