import { useState } from "react";
import { Scrollable } from "cs2/ui";
import { CATALOGUE, CatalogueCategory } from "./catalog";
import { CityBar } from "./city-bar";
import { CategoryPanel } from "./category-panel";
import { ItemStats, useCity, useFactors, useItems, windowActions } from "./window-bindings";
import { Sidebar } from "./sidebar";
import { c } from "./window-style";
import { useDrag } from "./use-drag";

const CLOSE_ICON = "Media/Glyphs/Close.svg";

export const StatisticsWindow = () => {
    const [selectedId, setSelected] = useState(CATALOGUE[0].id);
    const city = useCity();
    const items = useItems();
    const factors = useFactors();
    const drag = useDrag();
    const category: CatalogueCategory = CATALOGUE.find((entry) => entry.id === selectedId) ?? CATALOGUE[0];
    const stats = new Map<string, ItemStats>(items.map((item) => [item.key, item]));
    return (
        <div ref={drag.target} style={{ ...c.window, ...drag.style }}>
            <div style={c.header} onMouseDown={drag.start}>
                <span style={c.title}>Job Multiplier</span>
                <button style={c.close} onClick={() => windowActions.setOpen(false)}><div style={{ ...c.closeIcon, maskImage: `url(${CLOSE_ICON})` }} /></button>
            </div>
            <Scrollable style={c.cityScroll} vertical trackVisibility="scrollable">
                <CityBar city={city} />
            </Scrollable>
            <div style={c.columns}>
                <Sidebar selectedId={category.id} onSelect={setSelected} factors={factors} stats={stats} />
                <CategoryPanel category={category} stats={stats} factors={factors} />
            </div>
        </div>
    );
};
