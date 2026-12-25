import { Scrollable } from "cs2/ui";
import { CATALOGUE } from "./catalog";
import { signed } from "./format";
import { categoryFactor, FactorState, ItemStats } from "./window-bindings";
import { c, tone } from "./window-style";

interface SidebarProps {
    selectedId: string;
    onSelect: (id: string) => void;
    factors: FactorState | null;
    stats: Map<string, ItemStats>;
}

const changeOf = (items: { key: string }[], stats: Map<string, ItemStats>) =>
    items.reduce((sum, item) => sum + (stats.get(item.key)?.total ?? 0) - (stats.get(item.key)?.current ?? 0), 0);

export const Sidebar = ({ selectedId, onSelect, factors, stats }: SidebarProps) => {
    const allChange = changeOf(CATALOGUE.flatMap((category) => category.groups.flatMap((group) => group.items)), stats);
    return (
        <div style={c.side}>
            <Scrollable style={c.sideList} vertical trackVisibility="scrollable">
                <div style={c.sideContent}>
                    {CATALOGUE.map((category) => {
                        const overrides = category.groups.flatMap((group) => group.items).filter((item) => stats.get(item.key)?.custom).length;
                        const change = changeOf(category.groups.flatMap((group) => group.items), stats);
                        return (
                            <button key={category.id} style={{ ...c.catButton, ...(category.id === selectedId ? c.catButtonOn : {}) }} onClick={() => onSelect(category.id)}>
                                <img src={category.icon} style={c.catIcon} />
                                <span style={c.catName}>{category.name}</span>
                                <div style={c.catFigures}>
                                    <span style={c.catFactor}>{`${categoryFactor(factors, category.id)}%${overrides > 0 ? ` - ${overrides}` : ""}`}</span>
                                    <span style={{ ...c.catChange, ...tone(change) }}>{change === 0 ? "" : signed(change)}</span>
                                </div>
                            </button>
                        );
                    })}
                </div>
            </Scrollable>
            <div style={c.sideTotal}>
                <span style={c.sideTotalLabel}>All categories</span>
                <span style={{ ...c.sideTotalValue, ...tone(allChange) }}>{`${signed(allChange)} jobs`}</span>
            </div>
            <div style={c.note}>100% = vanilla. Companies with a worker number fixed in Change Company are never touched.</div>
        </div>
    );
};
