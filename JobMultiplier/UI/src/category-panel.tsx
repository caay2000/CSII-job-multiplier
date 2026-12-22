import { CatalogueCategory, CatalogueEntry } from "./catalog";
import { ItemRow } from "./item-row";
import { count } from "./format";
import { Stepper } from "./stepper";
import { categoryFactor, FactorState, ItemStats, windowActions } from "./window-bindings";
import { ROW_COLUMNS, c } from "./window-style";

interface CategoryPanelProps {
    category: CatalogueCategory;
    stats: Map<string, ItemStats>;
    factors: FactorState | null;
}

const EMPTY: ItemStats = { key: "", name: "", buildings: 0, gameMax: 0, current: 0, occupied: 0, outside: 0, fixed: 0, multiplied: 0, total: 0, factor: 100, custom: false };

export const CategoryPanel = ({ category, stats, factors }: CategoryPanelProps) => {
    const services = category.id === "services";
    const factor = categoryFactor(factors, category.id);
    const entries = category.groups.flatMap((group) => group.items);
    const totals = entries.map((entry) => stats.get(entry.key) ?? EMPTY).reduce((sum, item) => ({
        gameMax: sum.gameMax + item.gameMax, current: sum.current + item.current, occupied: sum.occupied + item.occupied,
        outside: sum.outside + item.outside, multiplied: sum.multiplied + item.multiplied, fixed: sum.fixed + item.fixed, total: sum.total + item.total,
    }), { gameMax: 0, current: 0, occupied: 0, outside: 0, multiplied: 0, fixed: 0, total: 0 });
    const head = ROW_COLUMNS(services);
    return (
        <div style={c.main}>
            <div style={c.all}>
                <h2 style={c.allTitle}>All {category.name.toLowerCase()}<span style={c.allSub}>Applies to every row below without a custom value.</span></h2>
                <Stepper value={factor} onSet={(value) => windowActions.setCategoryFactor(category.id, value)} />
            </div>
            <div style={c.totals}>
                <Total label="Game max" value={totals.gameMax} />
                <Total label="Current" value={totals.current} />
                <Total label="Occupied" value={totals.occupied} />
                <Total label="Outside commuters" value={totals.outside} />
                <Total label="Multiplied" value={totals.multiplied} />
                {!services && <Total label="Fixed in Change Company" value={totals.fixed} />}
                <Total label="Total" value={totals.total} />
            </div>
            <div style={{ ...c.head, gridTemplateColumns: head }}>
                <div>Area</div><div /><div style={{ textAlign: "right" }}>Game max</div><div style={{ textAlign: "right" }}>Current</div>
                <div style={{ textAlign: "right" }}>Occupied</div><div style={{ textAlign: "right" }}>Outside</div>
                <div style={{ textAlign: "center" }}>Factor</div><div style={{ textAlign: "right" }}>Multiplied</div>
                {!services && <div style={{ textAlign: "right" }}>Fixed (CC)</div>}
                <div style={{ textAlign: "right" }}>Total</div>
            </div>
            <div style={c.list}>
                {category.groups.map((group) => (
                    <div key={group.name}>
                        <h3 style={c.groupTitle}>{group.name}</h3>
                        {group.items.map((entry: CatalogueEntry) => (
                            <ItemRow key={entry.key} entry={entry} stats={stats.get(entry.key) ?? { ...EMPTY, key: entry.key, factor }} services={services} />
                        ))}
                    </div>
                ))}
            </div>
            <div style={c.foot}>
                <div style={c.status}>{factors?.changed ? "Pending changes. Applying them arrives in a later version." : "No pending changes. Applying changes arrives in a later version."}</div>
                <button style={c.footButton} onClick={() => windowActions.restoreVanilla()}>Restore vanilla</button>
                <button style={c.applyButton} disabled title="Applying changes arrives in a later version">Apply</button>
            </div>
        </div>
    );
};

const Total = ({ label, value }: { label: string; value: number }) => (
    <div>
        <span style={c.totalStat}>{label}</span>
        <span style={c.totalValue}>{count(value)}</span>
    </div>
);
