# Feature: Job Multiplier

**Fecha:** 2026-12-22
**Estado:** Propuesta (revisada contra el código descompilado del juego; nada probado en partida)

## Resumen
Mod de Cities: Skylines II que multiplica los puestos de trabajo por un porcentaje configurable por categoría
(industria, comercio, oficinas, servicios de la ciudad) y por elemento dentro de cada una, con una ventana en el
juego que muestra el efecto antes de aplicarlo.

## Problema / motivación
La ciudad tiene muchos habitantes y pocos empleos, y el jugador no quiere resolverlo con zonas industriales enormes.

## Alcance
### Dentro de alcance
- Porcentaje por categoría y por elemento. Un elemento sin valor propio hereda el de su categoría.
- Rango 25 %–500 %, pasos de 5 (un valor escrito a mano se redondea al paso). 100 % = juego sin cambios.
- Ventana propia según `docs/mockups/multiplier-window.html` (textos en inglés), con botón **Apply**.
- Ciudad: empleos antes y después, ocupados, ocupados por gente de fuera, vacantes antes y después, parados.
  Vacantes y parados se separan en **con y sin estudios**.
- Categoría y elemento: tope del juego, puestos actuales, ocupados, de fuera, multiplicado, fijado en Change Company,
  total. La columna de Change Company no aparece en servicios.
- Compatibilidad con Change Company.

### Fuera de alcance (explícito)
- Compatibilidad con Realistic Workplaces and Households (si está cargado, el mod avisa y no modifica nada).
- Cambiar salarios, educación requerida, producción o demanda. El mod no los toca, pero las vacantes nuevas sí
  influyen en la demanda industrial y residencial del juego.
- Desglose por nivel de estudios fila a fila (posible ampliación).
- Puestos de conexiones exteriores.

## Catálogo de elementos
| Categoría | Elementos |
|---|---|
| Industria | 18 productos elaborados, 10 materias primas (extractoras), almacenes |
| Comercio | los 16 recursos que venden las tiendas |
| Oficinas | Software, Telecom, Financial, Media |
| Servicios | colegios por nivel, investigación, sanidad, funerarias, policía, cárceles, administración, asistencia social, bomberos, catástrofes, basura, electricidad, agua, mantenimiento de carreteras, correos, telecomunicaciones, transporte por tipo, aparcamientos, parques, **Other** |

La lista exacta está en `tools/build_mockup.py`.

Clasificación de servicios:
- Un edificio que encaja en varios elementos (p. ej. estación de bus y metro) va al primero según el orden del catálogo.
- El que no encaja en ninguno va a **Other** y se registra en el log.
- Las ampliaciones se asignan con `ServiceUpgrade.m_Buildings`. Una ampliación compartida entre elementos distintos
  usa el factor de la categoría Servicios.

## Reglas de negocio e invariantes
1. **Lo que está al 100 % no se toca.** La IA del juego sigue decidiendo sus puestos.
2. **Factor distinto de 100 %:** el número queda fijado; la IA de la empresa no puede recortarlo ni ampliarlo.
3. **Nunca se acumula.** El resultado sale siempre de un valor base, nunca del valor ya multiplicado.
4. **Empresas:** `puestos = max(tope del edificio, puestos originales) × factor`. El tope es el que calcula el juego
   (`CompanyUtils.Get*FittingWorkers`). Los **puestos originales** son los que tenía la empresa la primera vez que se le
   aplica un factor distinto de 100 %, y se guardan en la partida junto con su edificio. Así no se pierden empleos en
   los casos en que el juego no respeta el tope (almacenes, comercios, extractoras y algunas industrias y oficinas).
   - Una mudanza descarta los puestos originales: la base pasa a ser solo el tope del edificio nuevo (no se lee el
     valor actual, que ya está multiplicado).
   - Una subida de nivel o una extractora que crece suben el tope y se recalculan solas.
   - Para industrias únicas se usa el mismo nivel que usa la IA de la empresa.
   - Si la base es 0 (extractora sin área y sin puestos), no se toca.
5. **Redondeo:** hacia arriba si el factor supera 100 %, al más cercano si no. Mínimo 1. Un valor original de 0 sigue
   en 0.
6. **Volver a 100 %:** en empresas se restauran los puestos originales (el tope, si hubo mudanza), se borra el dato
   guardado y el juego recupera el control. En servicios se restaura el valor original.
7. **Change Company:** una empresa con `WorkplacesOverride` no se toca ni se cuenta como multiplicada, y sus puestos
   originales quedan descartados (su número actual es el que puso el jugador). Si se quita el valor fijo, la base es
   el tope.
8. **Servicios:** `valor original × factor`, sobre el prefab del edificio y sus ampliaciones, con el cálculo del juego
   (`CityUtils.GetCityServiceWorkplaceMaxWorkers`). Se multiplican `m_MaxWorkers` **y** `m_MinimumWorkersLimit`; sin
   el segundo, un colegio con pocos alumnos no cambia.
9. **Subir puestos da periodo de gracia** de eficiencia, como hace el juego con un edificio nuevo o ampliado (resta
   `m_ServiceBuildingEfficiencyGracePeriod` a `m_EfficiencyCooldown`). Se aplica a servicios y empresas, para evitar
   apagones y penalizaciones mientras contratan.
10. Bajar un factor despide al exceso de trabajadores (lo hace el juego).
11. Los factores se guardan **por partida**. En **cada** carga o partida nueva se reescriben todos los prefabs de
    servicios como `valor original × factor de esta partida` (100 % si no hay datos), antes del primer tick.

## Ventana
- Los cambios no tienen efecto hasta **Apply**. Cerrar la ventana descarta los pendientes.
- **Restore vanilla:** pone todo a 100 % y aplica en un solo paso.
- La previsualización se calcula edificio a edificio, para que coincida con lo que se aplica.

## Diseño técnico
Contexto y hallazgos en `docs/technical-notes.md`. Multiplicar `m_MaxWorkersPerCell` queda descartado: se escriben las
instancias.

- **Empresas:** se escribe `WorkProvider.m_MaxWorkers`. No se modifican prefabs de empresa.
- **Orden:** un solo registro, `UpdateAfter` de `IndustrialAISystem`, con intervalo 1 y consulta barata.
  `WorkProviderSystem` va antes en `SystemOrder` y ve el valor corregido en el tick siguiente. No registrar a la vez
  `UpdateAfter` y `UpdateBefore`: el sistema se ejecutaría dos veces. Un intervalo mayor propio ya descolocó los
  sistemas de MapExt.
- **Rendimiento:** la pasada de empresas es un job con Burst y dependencias normales, sin `Complete()` en cada tick.
- **Servicios:** multiplicar los prefabs (necesario en colegios, que el juego recalcula en cada pasada) y reescribir los
  edificios ya construidos. El valor original se conserva en memoria, tomado antes de la primera modificación.
- **Persistencia:** los factores, serializados en la partida, y un componente serializado por empresa multiplicada con
  sus puestos originales y su edificio. Verificar que la partida carga sin el mod.
- **Estadísticas:** solo con la ventana abierta y cada pocos segundos. De fuera = `CitizenFlags.Commuter`;
  parados = `CountHouseholdDataSystem`.

## Plan de implementación
Estructura como `CSII-simple-transport`: `JobMultiplier/{Core,Components,Systems,Settings,Panel,UI}` y
`JobMultiplier.Tests`. La lógica (herencia de factores, objetivo, redondeos, agregados) va en `Core`, sin Unity y con
tests. Cada fase es una versión con su PR y revisión.

| Fase | Versión | Contenido | Se da por buena cuando |
|---|---|---|---|
| 1a | 0.1.0 | Esqueleto, `Core` con tests, clasificación de empresas y edificios volcada al log, sin modificar nada | Compila, pasa los tests y el log clasifica la ciudad |
| 1b | 0.1.1 | Estadísticas (puestos actuales frente a tope) expuestas a la UI y al log | Las cifras cuadran con los paneles del juego |
| 1c | 0.1.2 | Ventana según la maqueta, con los cambios pendientes, aún sin aplicar nada | Se abre en el juego y muestra las cifras |
| 2 | 0.1.3 | Factores, herencia y persistencia; multiplicador de servicios | Un colegio con pocos alumnos y un servicio normal mantienen su número tras guardar, cargar y volver a 100 %; cargar otra partida en la misma sesión no arrastra factores; no hay apagones al aplicar |
| 3a | 0.1.4 | Multiplicador de empresas | Los números aguantan varios días de juego sin despidos en bucle; se anotan número de empresas y quiebras antes y después |
| 3b | 0.1.5 | Change Company, mudanzas y subidas de nivel | Las fijadas no cambian; mudanza y subida de nivel dan `base × factor` sin acumular |
| 4 | 0.1.6 | Ficha | Publicable |

No hay arnés HTML: la ventana se prueba directamente en el juego.

## Desinstalación
Pulsar **Restore vanilla** y guardar antes de quitar el mod. Si no:
- Los colegios se corrigen solos.
- El resto de servicios sigue multiplicado hasta que se amplíe.
- Industria y oficinas vuelven al tope en la siguiente pasada de su IA.
- Comercio y extractoras pueden no bajar nunca: su IA no limita al tope.
- Empresas: los puestos originales guardados en la partida se pierden con el mod. Sin **Restore vanilla** antes, las empresas se quedan multiplicadas; al reinstalar el mod, se capturan ya multiplicadas y se multiplican otra vez.

## Maqueta: cambios pendientes
- Separar **Game max** y **Current** en lugar de "Original", y que las empresas fijadas por Change Company no hagan
  parecer que hay más ocupados que puestos.
- En la categoría, mostrar el total en vez de "New jobs here".
- Cambiar "Reset everything" por **Restore vanilla**.
- Quitar "Fixed (CC)" en servicios.
- Añadir vacantes y parados con y sin estudios en la cabecera de ciudad.

## Preguntas abiertas / riesgos
- **Economía:** el recorte de la IA es lo que salva a una empresa que pierde dinero o llena el almacén. Fijada por
  encima, puede quebrar y marcharse (`CompanyMoveAwaySystem`). En servicios, los sueldos suben el gasto de la ciudad.
  Con el tope como base, el efecto es mayor; en extractoras grandes el tope puede ser muy alto. Se mide en la fase 3a.
- **El paro puede no bajar:** las vacantes con estudios (niveles 2-4) atraen gente de fuera
  (`CommuterSpawnSystem`); las de niveles 0-1 no.
- **Almacenes:** ninguna IA cambia sus puestos; verificar en el juego que tienen empleados. Si no, sobra la fila.
- **Ampliaciones de servicios:** verificar en el juego cuáles se comparten entre elementos.
- **Factores por partida o globales:** se propone por partida.
