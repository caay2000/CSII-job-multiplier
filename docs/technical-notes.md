# Job Multiplier mod — design notes (2026-12-22)

> Research history. Where it disagrees with `docs/feature/feature_261222_job-multiplier.md`, the spec wins.
> Superseded: "no new components" as a save-compatibility argument, "multiply prefabs and do not touch instances",
> multiplying `m_MaxWorkersPerCell`, and storing a per-company base value.
> Also outdated: `WorkplaceData` is not restored already multiplied on load (the in-memory prefabs are used),
> and game modes do not write it.

## Idea
Very simple CS2 mod that multiplies the number of jobs by a configurable factor (percentage) per category:
industry, commerce, offices and government/service buildings.
Four sliders in the options page. No new components, so saves stay compatible.

## Technical basis
- Jobs come from `WorkplaceData.m_MaxWorkers` on building/company prefabs.
- They are copied to `WorkProvider.m_MaxWorkers` on each instance.
- Categories: industry/commerce/office via `ZoneData` (`AreaType`, `Office` flag). Government/services have no zone: probably via `ServiceObjectData` (UNVERIFIED, check in game code).
- Game systems that write `WorkProvider.m_MaxWorkers`: `CityServiceWorkplaceInitializeSystem`, `PropertyProcessingSystem`, `WorkProviderSystem`, `CommercialAISystem`, `ExtractorAISystem`, `IndustrialAISystem`.

## Pitfalls
1. Existing buildings already hold a computed `WorkProvider.m_MaxWorkers`.
2. Idempotency: never multiply the current value on every load; keep the base value or recompute from the original prefab (otherwise the factor accumulates).
3. Economy: more jobs means less unemployment, and production scales with workers, so a 2x factor is not neutral.
4. Education split should stay proportional (multiplying the total is normally fine).
5. Compatibility: Realistic Workplaces and Households (RWH) already touches this; check what it does.

## Change Company (rcav8tr/CS2Mod-ChangeCompany) analysis
Repo cloned and read (files: `Systems/CompanyWorkplacesSystem.cs`, `RWHCompanyWorkplacesSystem.cs`, `ChangeCompanySystem.cs`, `Components/WorkplacesOverride.cs`).
- It does NOT touch prefab `WorkplaceData`. It works only on instance `WorkProvider.m_MaxWorkers`.
- It has a `WorkplacesOverride` component (int Value). After `CommercialAISystem`/`ExtractorAISystem`/`IndustrialAISystem` run (Harmony postfix on `OnUpdate`, with `Dependency.Complete()`), it rewrites `m_MaxWorkers` to the override value for companies that have it.
- It has a postfix patch for RWH systems (`WorkplaceUpdateSystem`, `RestoreWorkplaceCapacitySystem`, `WarehouseUpdateSystem`), the same kind of conflict we would have.
- When changing a company it computes initial workers as `max(1, 2*maxFitting/3)` with `CompanyUtils.GetCommercialMaxFittingWorkers` / `GetIndustrialAndOfficeFittingWorkers` / `GetExtractorFittingWorkers`, which read `WorkplaceData`. A new company therefore comes out already multiplied if we multiply the prefabs.
- `KeepWorkplacesOverrideAfterChange` setting keeps the override on the new company.

### Conclusion / decision
- Multiply `WorkplaceData.m_MaxWorkers` on the PREFABS and do not touch instances. It cooperates with Change Company without patches; the company AIs converge in a few game days.
- Respect companies with `WorkplacesOverride`: a value fixed by the player wins.
- If we ever force instance values, exclude entities that have `WorkplacesOverride`.

## Pending
- Read `WorkProviderSystem` and `CityServiceWorkplaceInitializeSystem` (decompiled game code) for government/service buildings: do they refresh `m_MaxWorkers` from the prefab?
- Check RWH behavior (it may overwrite `WorkplaceData` or `m_MaxWorkers`).
- Verify how to classify government buildings.
- Create the repo `CSII-job-multiplier` following the structure of the other mods (e.g. `~/workspace/CSII-simple-transport`).
- Decide how to apply factor changes at runtime (reapply from stored base values).

## Update 2026-12-22: RWH review and game code check (supersedes "Conclusion / decision")
- WRONG above: company staffing limits do not come from `WorkplaceData.m_MaxWorkers`. They come from
  `ServiceCompanyData.m_MaxWorkersPerCell` (commerce) and `IndustrialProcessData.m_MaxWorkersPerCell`
  (industry, office, extractors), via `CompanyUtils.Get*FittingWorkers`. Change Company uses the same functions.
- `WorkplaceData.m_MaxWorkers` drives city services only (`CityUtils.GetCityServiceWorkplaceMaxWorkers`).
- `CityServiceWorkplaceInitializeSystem` runs only on created/upgraded buildings; `WorkProviderSystem` (interval 32)
  recomputes only schools and outside connections. Existing services need `WorkProvider.m_MaxWorkers` written by us.
- City services are identified by `CityServiceUpkeep`.
- Company AIs step workers by 1-2 per update, so existing companies need a one-off rescale when the factor changes
  (store the applied factor in the save). New companies are already scaled by the prefab.
- Periodic pass: recompute services (idempotent) and detect factor changes.
- Skip entities with `ChangeCompany.WorkplacesOverride` (detect the type at runtime, as RWH does in
  `Compatibility/ChangeCompanyCompatibility.cs`).
- Uninstall: services keep the multiplied saved value; set x1 and save before removing the mod.
- To verify: these prefab components are serializable, so always compute as authored value x factor, never current x factor.
- To verify: side effects of `m_MaxWorkersPerCell` on company property search (`*FindPropertySystem`).
- RWH (v2.6.4): computes jobs from building geometry and writes instances; not to be supported.

## m_MaxWorkersPerCell: verified on the full IL of Game.dll (2026-12-22)
- Readers: `CompanyUtils.Get{Commercial,IndustrialAndOffice,Extractor}FittingWorkers`, `CommercialFindPropertySystem.Evaluate`,
  `IndustrialFindPropertySystem.Evaluate` (non-storage), `ZonePrefabInitializeSystem` (prefab init only, industrial non-office
  estimates), debug print, Serialize/Deserialize. Writers: `ServiceCompany`, `ProcessingCompany`, `StorageCompany` Initialize.
  Game modes do not modify it.
- It is a CEILING, not the job count: company AIs move `WorkProvider.m_MaxWorkers` between 5 and the ceiling according to
  profit and stock, so x2 does not guarantee 2x jobs.
- FindProperty: land value penalty is divided by it, so a higher factor makes companies tolerate pricier land.
- Offices = processes whose output resource has weight 0 (`EconomyUtils.IsOfficeResource`). Storage companies also carry
  `IndustrialProcessData`.
- Extractor AI jumps to min(80, ceiling) below 80; commercial/extractor AIs do not clamp down when the ceiling shrinks.
