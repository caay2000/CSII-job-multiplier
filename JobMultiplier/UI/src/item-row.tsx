import { CatalogueEntry } from "./catalog";
import { count } from "./format";
import { Stepper } from "./stepper";
import { ItemStats, windowActions } from "./window-bindings";
import { ROW_COLUMNS, c } from "./window-style";

interface ItemRowProps {
    entry: CatalogueEntry;
    stats: ItemStats;
    services: boolean;
}

export const ItemRow = ({ entry, stats, services }: ItemRowProps) => {
    const up = stats.multiplied > stats.gameMax;
    return (
        <div style={{ ...c.row, gridTemplateColumns: ROW_COLUMNS(services) }}>
            <div style={c.rowName}>
                <img src={entry.icon} style={c.rowIcon} />
                <span style={c.rowLabel} title={entry.name}>{entry.name}</span>
            </div>
            <div style={{ ...c.tag, ...(stats.custom ? c.tagCustom : {}) }}>{stats.custom ? "custom" : "inherited"}</div>
            <div style={c.num}>{count(stats.gameMax)}</div>
            <div style={c.num}>{count(stats.current)}</div>
            <div style={c.num}>{count(stats.occupied)}</div>
            <div style={{ ...c.num, ...c.numOutside }}>{count(stats.outside)}</div>
            <div style={{ display: "flex", alignItems: "center", gap: "4rem" }}>
                <Stepper value={stats.factor} onSet={(value) => windowActions.setItemFactor(entry.key, value)} />
                <button style={stats.custom ? c.resetButton : c.resetHidden} title="Inherit again" onClick={() => windowActions.clearItemFactor(entry.key)}>↺</button>
            </div>
            <div style={{ ...c.numResult, ...(up ? c.numUp : {}) }}>{count(stats.multiplied)}</div>
            {!services && <div style={{ ...c.num, ...(stats.fixed > 0 ? c.numFixed : {}) }}>{stats.fixed > 0 ? count(stats.fixed) : "–"}</div>}
            <div style={c.numResult}>{count(stats.total)}</div>
        </div>
    );
};
