import { CatalogueEntry } from "./catalog";
import { count, percentChange, signed } from "./format";
import { Stepper } from "./stepper";
import { ItemStats, windowActions } from "./window-bindings";
import { c, cell, nameCell, tone, WIDTH } from "./window-style";

interface ItemRowProps {
    entry: CatalogueEntry;
    stats: ItemStats;
    services: boolean;
}

export const ItemRow = ({ entry, stats, services }: ItemRowProps) => {
    const change = stats.total - stats.current;
    return (
        <div style={c.row}>
            <div style={nameCell}>
                <img src={entry.icon} style={c.rowIcon} />
                <span style={c.rowLabel}>{entry.name}</span>
            </div>
            <div style={{ ...c.tag, ...(stats.custom ? c.tagCustom : {}) }}>{stats.custom ? "custom" : "inherited"}</div>
            <div style={cell(WIDTH.number)}>{count(stats.gameMax)}</div>
            <div style={cell(WIDTH.number)}>{count(stats.current)}</div>
            <div style={cell(WIDTH.number)}>{count(stats.occupied)}</div>
            <div style={{ ...cell(WIDTH.number), ...c.outside }}>{count(stats.outside)}</div>
            <div style={c.factorCell}>
                <Stepper value={stats.factor} muted={!stats.custom} onSet={(value) => windowActions.setItemFactor(entry.key, value)} />
                <button style={stats.custom ? c.resetButton : c.resetHidden} onClick={() => windowActions.clearItemFactor(entry.key)}>Reset</button>
            </div>
            <div style={{ ...cell(WIDTH.number), ...c.bold, ...(stats.multiplied > stats.gameMax ? c.up : {}) }}>{count(stats.multiplied)}</div>
            {!services && <div style={{ ...cell(WIDTH.number), ...(stats.fixed > 0 ? c.fixed : {}) }}>{stats.fixed > 0 ? count(stats.fixed) : "-"}</div>}
            <div style={{ ...cell(WIDTH.number), ...c.bold }}>{count(stats.total)}</div>
            <div style={{ ...cell(WIDTH.change), ...tone(change) }}>
                <span style={c.bold}>{signed(change)}</span>
                <span style={c.percent}>{percentChange(stats.current, stats.total)}</span>
            </div>
        </div>
    );
};
