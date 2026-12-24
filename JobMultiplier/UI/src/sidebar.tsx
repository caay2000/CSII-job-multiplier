import { Scrollable } from "cs2/ui";
import { CATALOGUE } from "./catalog";
import { categoryFactor, FactorState, ItemStats } from "./window-bindings";
import { c } from "./window-style";

interface SidebarProps {
    selectedId: string;
    onSelect: (id: string) => void;
    factors: FactorState | null;
    stats: Map<string, ItemStats>;
}

export const Sidebar = ({ selectedId, onSelect, factors, stats }: SidebarProps) => (
    <div style={c.side}>
        <Scrollable style={c.sideList} vertical trackVisibility="scrollable">
            <div style={c.sideContent}>
                {CATALOGUE.map((category) => {
                    const overrides = category.groups.flatMap((group) => group.items).filter((item) => stats.get(item.key)?.custom).length;
                    return (
                        <button key={category.id} style={{ ...c.catButton, ...(category.id === selectedId ? c.catButtonOn : {}) }} onClick={() => onSelect(category.id)}>
                            <img src={category.icon} style={c.catIcon} />
                            <span style={c.catName}>{category.name}</span>
                            <span style={c.catFactor}>{`${categoryFactor(factors, category.id)}%${overrides > 0 ? ` - ${overrides}` : ""}`}</span>
                        </button>
                    );
                })}
            </div>
        </Scrollable>
        <div style={c.note}>100% = vanilla. Companies with a worker number fixed in Change Company are never touched.</div>
    </div>
);
