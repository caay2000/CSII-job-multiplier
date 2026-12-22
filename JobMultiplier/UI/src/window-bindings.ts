import { bindValue, trigger, useValue } from "cs2/api";

export const WINDOW_GROUP = "JobMultiplier.Statistics";
export const STEP_PERCENT = 5;

export interface CityStats {
    buildings: number;
    jobsBefore: number;
    jobsAfter: number;
    occupied: number;
    outside: number;
    vacanciesBefore: number;
    vacanciesAfter: number;
    vacanciesUneducated: number;
    vacanciesEducated: number;
    vacanciesUneducatedAfter: number;
    vacanciesEducatedAfter: number;
    unemployed: number;
    unemployedUneducated: number;
    unemployedEducated: number;
}

export interface ItemStats {
    key: string;
    buildings: number;
    gameMax: number;
    current: number;
    occupied: number;
    outside: number;
    fixed: number;
    multiplied: number;
    total: number;
    factor: number;
    custom: boolean;
}

export interface CategoryFactor {
    id: string;
    factor: number;
}

export interface FactorState {
    changed: boolean;
    companies: boolean;
    blocked: boolean;
    categories: CategoryFactor[];
}

const open$ = bindValue<boolean>(WINDOW_GROUP, "open", false);
const city$ = bindValue<CityStats | null>(WINDOW_GROUP, "city", null);
const items$ = bindValue<ItemStats[]>(WINDOW_GROUP, "items", []);
const factors$ = bindValue<FactorState | null>(WINDOW_GROUP, "factors", null);

export const useWindowOpen = () => useValue(open$);
export const useCity = () => useValue(city$);
export const useItems = () => useValue(items$);
export const useFactors = () => useValue(factors$);

export const categoryFactor = (factors: FactorState | null, id: string) =>
    factors?.categories.find((entry) => entry.id === id)?.factor ?? 100;

export const windowActions = {
    setOpen: (open: boolean) => trigger(WINDOW_GROUP, "setOpen", open),
    setCategoryFactor: (id: string, factor: number) => trigger(WINDOW_GROUP, "setCategoryFactor", id, factor),
    setItemFactor: (key: string, factor: number) => trigger(WINDOW_GROUP, "setItemFactor", key, factor),
    clearItemFactor: (key: string) => trigger(WINDOW_GROUP, "clearItemFactor", key),
    restoreVanilla: () => trigger(WINDOW_GROUP, "restoreVanilla"),
    apply: () => trigger(WINDOW_GROUP, "apply"),
};
