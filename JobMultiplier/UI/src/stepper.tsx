import { useState } from "react";
import { c } from "./window-style";

export const STEP = 5;

export const Stepper = ({ value, onSet }: { value: number; onSet: (value: number) => void }) => {
    const [draft, setDraft] = useState<string | null>(null);
    const commit = () => {
        if (draft !== null) {
            const parsed = parseFloat(draft);
            if (!isNaN(parsed)) onSet(parsed);
        }
        setDraft(null);
    };
    return (
        <div style={c.stepper}>
            <button style={c.stepButton} onClick={() => onSet(value - STEP)}>−</button>
            <input style={c.stepInput} value={draft ?? `${value} %`} onChange={(e) => setDraft(e.target.value)}
                onBlur={commit} onKeyDown={(e) => { if (e.key === "Enter") commit(); }} />
            <button style={c.stepButton} onClick={() => onSet(value + STEP)}>+</button>
        </div>
    );
};
