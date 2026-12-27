# Changelog

## 0.1.11 (2026-12-27)
- Lower performance cost: the company pass runs once every 64 simulation ticks over all companies instead of every tick (it cost about 14 ms per frame at the highest game speed in a large city). New or recalculated companies are adjusted within about a second; changing a factor or loading a save still applies immediately.
- With verbose logging, the main-thread time of each pass is logged.

## 0.1.10 (2026-12-25)
- New Change column (Total minus Current, in jobs and percent) per row, a Jobs change total per category, the change per category in the sidebar and the change of the whole city under City jobs.
- New Legend button in the footer that explains every figure of the window.

## 0.1.9 (2026-12-24)
- Fixes the 0.1.8 window layout in game: the table fills the window again and the city figures are no longer cut off.

## 0.1.8 (2026-12-24)
- The window can be dragged by its title bar; it stays inside the screen and keeps its position until the game closes.
- On small screens or large UI scales the table and sidebar scroll, and Apply and Restore vanilla stay visible.

## 0.1.7 (2026-12-23)
- First public release: job multipliers for industry, commerce, offices and services, with a preview window and Restore vanilla.
- The Apply button looks active when there are pending changes, and the close X is shown in a lighter colour.

## 0.1.6 (2026-12-22)
- Ficha para publicar: descripción en inglés, miniatura y guía de instalación, uso, límites y desinstalación en el README. Sin cambios de comportamiento en el juego.

## 0.1.5 (2026-12-22)
- Las empresas fijadas con Change Company no se tocan y su base pasa a ser el tope del edificio: al quitar el valor fijo ya no se lee el número del jugador.
- Apply y Restore vanilla actúan al momento también con el juego en pausa.
- El registro del resumen indica las empresas fijadas por Change Company. En modo detallado, lista las empresas por encima de max(5, tope) antes de fijarlas.

## 0.1.4 (2026-12-22)
- Multiplicador de empresas (industria, comercio, oficinas, extractoras y almacenes): los puestos se fijan a tope del edificio o puestos originales, por el factor. Apply y Restore vanilla actúan al momento.
- Los puestos originales se guardan en la partida por empresa. Una mudanza reinicia la base al tope del edificio nuevo. Las empresas fijadas con Change Company no se tocan.
- Los factores de empresas se guardan en la partida (formato 2). Las partidas de 0.1.3 cargan con los factores de servicios.
- Al subir puestos, las empresas reciben periodo de gracia de eficiencia.
- Con Realistic Workplaces cargado, el mod no escribe nada.

## 0.1.3 (2026-12-22)
- Apply activa los factores de servicios (colegios, servicios y ampliaciones), sobre sus valores originales. Industria, comercio y oficinas solo se previsualizan.
- Los factores de servicios se guardan en la partida. Restore vanilla vuelve a 100 % y aplica al momento. Al 100 % no se toca nada del juego.
- Al subir puestos, los servicios reciben periodo de gracia de eficiencia.
- Puertos y terminales de ferry y carga cuentan como Transporte marítimo. Con Realistic Workplaces cargado, el mod no escribe nada y Apply queda desactivado.

## 0.1.2 (2026-12-22)
- Ventana del mod en el juego, con el botón de la esquina superior izquierda. Muestra las cifras de ciudad, categorías y elementos de la maqueta, sin aplicar nada todavía.
- Columnas de tope del juego y puestos actuales; el total de cada categoría; sin columna "Fixed (CC)" en servicios.
- Vacantes y parados separados con y sin estudios, y vacantes antes y después.
- Factores por categoría y elemento en pasos de 5 %, con la previsión calculada por el mod. Restore vanilla vuelve todo a 100 %. Apply aparece desactivado. Cerrar la ventana descarta los cambios pendientes.

## 0.1.1 (2026-12-22)
- Estadísticas de ciudad y por elemento, calculadas en Core con tests: empleos antes y después, ocupados, ocupados por gente de fuera, vacantes y parados con y sin estudios, tope del juego y puestos fijados por Change Company.
- Las ampliaciones de servicios se asignan a su elemento con `ServiceUpgrade.m_Buildings`. Si son compartidas entre elementos, usan el factor de la categoría Servicios y se quedan con el edificio donde están instaladas.
- Ventana de estadísticas sin interfaz todavía: solo calcula mientras está abierta y refresca cada 3 segundos.
- El log al cargar la partida incluye las cifras de ciudad y las columnas nuevas por elemento. No modifica nada en la partida.

## 0.1.0 (2026-12-22)
- Esqueleto del mod y catálogo de elementos (Core, con tests): categorías, herencia de factores 25–500 % en pasos de 5, objetivo de empresas (tope × factor) y de servicios (original × factor) con redondeo, y clasificación de servicios por prioridad del catálogo.
- Solo lectura: al cargar una partida, vuelca al log de `Logs/JobMultiplier.log` el número de edificios, puestos actuales y tope del juego por elemento, y cada servicio sin clasificar. No modifica nada.
- Avisa en el log si Realistic Workplaces and Households está cargado.
