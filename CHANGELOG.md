# Changelog

## 0.1.1 (2026-12-22)
- Estadísticas de ciudad y por elemento, calculadas en Core con tests: empleos antes y después, ocupados, ocupados por gente de fuera, vacantes y parados con y sin estudios, tope del juego y puestos fijados por Change Company.
- Las ampliaciones de servicios se asignan a su elemento con `ServiceUpgrade.m_Buildings`. Si son compartidas entre elementos, usan el factor de la categoría Servicios y se quedan con el edificio donde están instaladas.
- Ventana de estadísticas sin interfaz todavía: solo calcula mientras está abierta y refresca cada 3 segundos.
- El log al cargar la partida incluye las cifras de ciudad y las columnas nuevas por elemento. No modifica nada en la partida.

## 0.1.0 (2026-12-22)
- Esqueleto del mod y catálogo de elementos (Core, con tests): categorías, herencia de factores 25–500 % en pasos de 5, objetivo de empresas (tope × factor) y de servicios (original × factor) con redondeo, y clasificación de servicios por prioridad del catálogo.
- Solo lectura: al cargar una partida, vuelca al log de `Logs/JobMultiplier.log` el número de edificios, puestos actuales y tope del juego por elemento, y cada servicio sin clasificar. No modifica nada.
- Avisa en el log si Realistic Workplaces and Households está cargado.
