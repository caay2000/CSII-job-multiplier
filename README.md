# Job Multiplier

Cities: Skylines II mod that multiplies city jobs by a percentage you choose, per category and per item.
Design: `docs/feature/` (spec). Research history: `docs/technical-notes.md`. Manual test list: `docs/in-game-checklist.md`.

Early version (0.1.6). It has not yet been tested much in game. Make a copy of your save before you use it.

## Features

- Multipliers from 25 % to 500 %, in steps of 5 %, for four categories: industry, commerce, offices and services.
- Each item starts at 100 % and follows its category until you set its own value.
- In-game window, opened with the button in the top-left corner. It shows city totals (jobs before and after, occupied, vacancies and unemployed, with and without education) and, for each category and item, the game's maximum, the current workers and the result of the factor.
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

## Build and test

Build without deploying:

```
dotnet build JobMultiplier/JobMultiplier.csproj
```

Tests:

```
dotnet test JobMultiplier.Tests/JobMultiplier.Tests.csproj
```

The output is copied to the game's mods folder only with `-p:Deploy=true`. The paths come from `ManagedPath` and `LocalModsPath` in `JobMultiplier/JobMultiplier.csproj`; override them on the command line if they differ.

Window (UI), in `JobMultiplier/UI`:

```
npm ci
npx tsc --noEmit
npx webpack
```

`ST_OUT` sets the output folder of the webpack bundle.

## Uninstall

1. Open the Job Multiplier window and press **Restore vanilla**.
2. Save the game.
3. Remove the mod.

If you skip the first two steps, services and companies can stay multiplied after the mod is gone, and the original company numbers stored in the save are lost.

## Log

The mod writes `Logs/JobMultiplier.log` in the game's data folder. It records the version and settings on load, the city classification and statistics, the factors applied on load and after each change, companies pinned, restored or left to Change Company, and exceptions from the mod.

The **Verbose log** option (Options, Main, General) adds one line per service building when a city loads.

Send this file with any bug report.

## Changes

See `CHANGELOG.md`.
