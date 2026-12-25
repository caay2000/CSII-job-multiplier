import { Scrollable } from "cs2/ui";
import { CatalogueCategory } from "./catalog";
import { ItemRow } from "./item-row";
import { count, percentChange, signed } from "./format";
import { Legend } from "./legend";
import { Stepper } from "./stepper";
import { categoryFactor, FactorState, ItemStats, windowActions } from "./window-bindings";
import { c, cell, nameCell, tone, WIDTH } from "./window-style";

interface CategoryPanelProps {
    category: CatalogueCategory;
    stats: Map<string, ItemStats>;
    factors: FactorState | null;
    showLegend: boolean;
    onToggleLegend: () => void;
}

const EMPTY: ItemStats = { key: "", buildings: 0, gameMax: 0, current: 0, occupied: 0, outside: 0, fixed: 0, multiplied: 0, total: 0, factor: 100, custom: false };
const ZERO = { gameMax: 0, current: 0, occupied: 0, outside: 0, multiplied: 0, fixed: 0, total: 0 };

export const CategoryPanel = ({ category, stats, factors, showLegend, onToggleLegend }: CategoryPanelProps) => {
    const services = category.id === "services";
    const factor = categoryFactor(factors, category.id);
    const canApply = !!factors?.changed && !factors.blocked;
    const totals = category.groups.flatMap((group) => group.items)
        .map((entry) => stats.get(entry.key) ?? { ...EMPTY, key: entry.key, factor })
        .reduce((sum, item) => ({
            gameMax: sum.gameMax + item.gameMax, current: sum.current + item.current, occupied: sum.occupied + item.occupied,
            outside: sum.outside + item.outside, multiplied: sum.multiplied + item.multiplied, fixed: sum.fixed + item.fixed, total: sum.total + item.total,
        }), ZERO);
    const change = totals.total - totals.current;
    return (
        <div style={c.main}>
            <div style={c.all}>
                <div style={c.allText}>
                    <span style={c.allTitle}>{`All ${category.name.toLowerCase()}`}</span>
                    <span style={c.allSub}>Applies to every row below without a custom value.</span>
                </div>
                <Stepper value={factor} muted={false} onSet={(value) => windowActions.setCategoryFactor(category.id, value)} />
            </div>
            <div style={c.totals}>
                <Total label="Game max" value={totals.gameMax} />
                <Total label="Current" value={totals.current} />
                <Total label="Occupied" value={totals.occupied} />
                <Total label="Outside commuters" value={totals.outside} />
                <Total label="Multiplied" value={totals.multiplied} />
                {!services && <Total label="Fixed in Change Company" value={totals.fixed} />}
                <Total label="Total" value={totals.total} />
                <div style={c.totalStat}>
                    <span style={c.totalLabel}>Jobs change</span>
                    <span style={{ ...c.totalValue, ...tone(change) }}>{signed(change)}</span>
                    <span style={{ ...c.totalDelta, ...tone(change) }}>{percentChange(totals.current, totals.total)}</span>
                </div>
            </div>
            <div style={c.head}>
                <div style={nameCell}>Area</div>
                <div style={{ width: `${WIDTH.tag}rem`, flex: "none" }} />
                <div style={cell(WIDTH.number)}>Game max</div>
                <div style={cell(WIDTH.number)}>Current</div>
                <div style={cell(WIDTH.number)}>Occupied</div>
                <div style={cell(WIDTH.number)}>Outside</div>
                <div style={{ ...cell(WIDTH.factor), textAlign: "center" }}>Factor</div>
                <div style={cell(WIDTH.number)}>Multiplied</div>
                {!services && <div style={cell(WIDTH.number)}>Fixed (CC)</div>}
                <div style={cell(WIDTH.number)}>Total</div>
                <div style={cell(WIDTH.change)}>Change</div>
            </div>
            {showLegend ? <Legend /> : <Scrollable style={c.list} vertical trackVisibility="reserve">
                <div style={c.listContent}>
                    {category.groups.map((group) => (
                        <div key={group.name}>
                            <div style={c.groupTitle}>{group.name}</div>
                            {group.items.map((entry) => (
                                <ItemRow key={entry.key} entry={entry} stats={stats.get(entry.key) ?? { ...EMPTY, key: entry.key, factor }} services={services} />
                            ))}
                        </div>
                    ))}
                </div>
            </Scrollable>}
            <div style={c.foot}>
                <div style={c.status}>{statusText(factors)}</div>
                <button style={c.footButton} onClick={onToggleLegend}>{showLegend ? "Hide legend" : "Legend"}</button>
                <button style={c.footButton} disabled={!!factors?.blocked} onClick={() => windowActions.restoreVanilla()}>Restore vanilla</button>
                <button style={canApply ? c.applyButton : { ...c.applyButton, ...c.applyDisabled }} disabled={!canApply} onClick={() => windowActions.apply()}>Apply</button>
            </div>
        </div>
    );
};

const statusText = (factors: FactorState | null) => {
    if (factors?.blocked) {
        return "Disabled: Realistic Workplaces and Households is loaded. Job Multiplier changes nothing in this city.";
    }
    if (factors?.changed) {
        return "Pending changes. Apply and Restore vanilla take effect at once, also while the game is paused.";
    }
    return "No pending changes.";
};

const Total = ({ label, value }: { label: string; value: number }) => (
    <div style={c.totalStat}>
        <span style={c.totalLabel}>{label}</span>
        <span style={c.totalValue}>{count(value)}</span>
    </div>
);
