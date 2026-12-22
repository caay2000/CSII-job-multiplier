import { useState } from "react";
import { STEP_PERCENT } from "./window-bindings";
import { c } from "./window-style";

export const Stepper = ({ value, muted, onSet }: { value: number; muted: boolean; onSet: (value: number) => void }) => {
    const [draft, setDraft] = useState<string | null>(null);
    const commit = () => {
        if (draft !== null) {
            const parsed = parseFloat(draft);
            if (!isNaN(parsed)) onSet(parsed);
        }
        setDraft(null);
    };
    const focus = (field: HTMLInputElement) => {
        setDraft(String(value));
        window.setTimeout(() => field.select(), 0);
    };
    return (
        <div style={c.stepper}>
            <button style={c.stepButton} onClick={() => onSet(value - STEP_PERCENT)}>-</button>
            <input style={{ ...c.stepInput, ...(muted ? c.stepInputMuted : {}) }} value={draft ?? `${value}%`}
                onFocus={(e) => focus(e.currentTarget)} onChange={(e) => setDraft(e.target.value)}
                onBlur={commit} onKeyDown={(e) => { if (e.key === "Enter") e.currentTarget.blur(); }} />
            <button style={c.stepButton} onClick={() => onSet(value + STEP_PERCENT)}>+</button>
        </div>
    );
};
