# Job Multiplier

Cities: Skylines II mod that multiplies city jobs by a percentage you choose, per category and per item.
Design: `docs/feature/` (spec). Research history: `docs/technical-notes.md`. Manual test list: `docs/in-game-checklist.md`.

Tested in a city of almost 200,000 inhabitants. It writes to your save, so make a copy before you use it.

## Screenshots

The window: industry at 100 % and with a pending change to 110 %.

![Industry at 100 %](docs/screenshots/window-industry-100.png)
![Industry at 110 %](docs/screenshots/window-industry-110.png)

Offices at 120 % (pending), with the companies fixed in Change Company shown apart, and city services.

![Offices at 120 %](docs/screenshots/window-offices-120.png)
![City services](docs/screenshots/window-services.png)

The game's own city statistics around a change: jobs, workers, unemployed and company wealth.

![Jobs](docs/screenshots/stats-jobs.png)
![Workers](docs/screenshots/stats-workers.png)
![Unemployed](docs/screenshots/stats-unemployed.png)
![Company wealth](docs/screenshots/stats-wealth.png)

## Features

- Multipliers from 25 % to 500 %, in steps of 5 %, for four categories: industry, commerce, offices and services.
- Each item starts at 100 % and follows its category until you set its own value (**Reset** on a row gives it back to the category).
- In-game window, opened with the button in the top-left corner. It shows city totals (jobs before and after, occupied, vacancies and unemployed, with and without education) and, for each category and item, the game's maximum, the current jobs, the occupied jobs, the result of the factor, the total and the change (total minus current, in jobs and percent). The **Legend** button explains every figure.
- Changes stay pending until **Apply**. Closing the window discards them. **Restore vanilla** sets everything back to 100 % at once.
- Apply and Restore vanilla also work while the game is paused.
- Companies: jobs = max(job capacity of the building, original jobs of the company) × factor.
- Services: original jobs × factor, for the building and its upgrades.
- Factors and original numbers are saved in each save, so each save keeps its own settings.
- Change Company: companies whose job number you set with Change Company are not changed.

## Limits

- Realistic Workplaces and Households: when it is loaded, the mod writes nothing and Apply is disabled. The window says so.
- Wages, education requirements, production and demand are not changed. New vacancies still affect the game's industrial and residential demand.
- Some buildings (commerce, warehouses, extractors) do not follow the game's job cap, so the mod uses their original number of jobs as the base.
- Outside connections are not multiplied.
- Inflated companies may go bankrupt or move away. More service jobs raise the city's expenses. Lowering a factor fires the workers above the new number. Unemployment may not go down.

## Install

1. Close the game.
2. Build and deploy the mod to the game's mods folder:

   ```
   dotnet build JobMultiplier/JobMultiplier.csproj -p:Deploy=true
   ```

   The paths come from `ManagedPath` and `LocalModsPath` in `JobMultiplier/JobMultiplier.csproj`. Override them on the command line if they differ. Without `-p:Deploy=true` nothing is copied.
3. Copy your save before the first load with the mod. Never overwrite the original save.

## Build and test

```
dotnet build JobMultiplier/JobMultiplier.csproj
dotnet test JobMultiplier.Tests/JobMultiplier.Tests.csproj
```

Window (UI), in `JobMultiplier/UI`:

```
npm ci
npx tsc --noEmit
npx webpack
```

`ST_OUT` sets the output folder of the webpack bundle.

## Uninstall

In every city where you used the mod:

1. Disable Realistic Workplaces and Households if it is loaded. With it loaded, the mod writes nothing, so Restore vanilla cannot run.
2. Open the Job Multiplier window and press **Restore vanilla**.
3. Save the game.
4. Remove the mod.

If you skip these steps, services and companies can stay multiplied after the mod is gone, and the original company numbers stored in the save are lost. Reinstalling the mod without restoring first can multiply them again.

## Log

The mod writes `Logs/JobMultiplier.log` in the game's data folder.

- On load: the services category percentage and the service multiplier result, the company multiplier result (companies pinned, restored and fixed by Change Company, and the number of company prefabs with a factor), and the city statistics block "City statistics (read-only), one line per catalogue item".
- After each change: the same summary lines with the new counts.
- Exceptions from the mod.

With **Verbose log** on (Options, Main, General), the log also gets one line per service building when a city loads, one line for each company above its maximum before it is pinned, and the components of any unclassified service.

Send this file with any bug report.

## Changes

See `CHANGELOG.md`.

## License

MIT License.
