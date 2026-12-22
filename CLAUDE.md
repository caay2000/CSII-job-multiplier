# Job Multiplier

Repo público `caay2000/CSII-job-multiplier`. Uso en `README.md`, diseño en `docs/feature/`,
investigación en `docs/technical-notes.md`, pruebas manuales en `docs/in-game-checklist.md`.

## Qué se ha hecho y por qué

- Objetivo: ciudad con muchos residentes y pocos puestos, sin tener que dibujar grandes zonas industriales.
- Factor por categoría con excepción por elemento, en ventana propia.
- Empresas: `max(tope del edificio, puestos originales) × factor`, porque el juego no respeta el tope en
  almacenes, extractoras, comercios y algunas oficinas e industrias (causa de estas dos últimas sin explicar).
- Las empresas fijadas con Change Company no se tocan. Sin soporte de Realistic Workplaces.
- Las 7 fases de la spec están mergeadas. Escribir en la partida es la parte delicada: revisar con lupa.

Las entradas nuevas de `CHANGELOG.md` van en inglés; las anteriores están en español.

## Estado y pendiente

- 0.1.7 desplegada y vista funcionando en partida (capturas en `docs/screenshots/`: empleos arriba y paro abajo).
  La checklist sigue sin pasarse punto por punto.
- Probar la checklist sobre una copia de la partida y leer `Logs/JobMultiplier.log`.
- Errores conocidos de la checklist: la sección 4 dice "overridden by" y el log "fixed by";
  tras subida de nivel se espera `max(tope, originales) × factor`.
- Sin medir el coste por tick ni confirmar que la partida carga al quitar el mod.
- Antes de publicar: en la ventana, Occupied supera a City jobs (90707 frente a 76571; industria 25847 frente a
  23054) y la gráfica del juego marca unos 91000 empleos. Oficinas y servicios cuadran. Sin investigar.
- Puede publicarse tras la próxima partida, con las capturas de `docs/screenshots/`.
- El mockup generado (`docs/mockups/multiplier-window.html`) lleva iconos, fuentes y textos del juego: no
  commitearlo. Se quitó del historial; las PRs 1 a 10 aún lo contienen y se ha aceptado.
- El mockup se genera con `tools/build_mockup.py`; la spec lo cita, pero no está en el repo.
