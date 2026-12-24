import { MouseEvent as ReactMouseEvent, useEffect, useRef, useState } from "react";

interface Point { x: number; y: number; }
interface Drag { mouse: Point; origin: Point; min: Point; max: Point; }

let saved: Point = { x: 0, y: 0 };

const clamp = (value: number, min: number, max: number) => Math.min(Math.max(value, min), Math.max(min, max));

const limits = (element: HTMLElement, origin: Point) => {
    const rect = element.getBoundingClientRect();
    return {
        min: { x: origin.x - rect.left, y: origin.y - rect.top },
        max: { x: origin.x + window.innerWidth - rect.right, y: origin.y + window.innerHeight - rect.bottom },
        measured: rect.width > 0 && rect.height > 0,
    };
};

const inside = (point: Point, min: Point, max: Point) => ({ x: clamp(point.x, min.x, max.x), y: clamp(point.y, min.y, max.y) });

export const useDrag = () => {
    const target = useRef<HTMLDivElement>(null);
    const drag = useRef<Drag | null>(null);
    const [position, setPosition] = useState(saved);

    const moveTo = (point: Point) => {
        saved = point;
        setPosition(point);
    };

    useEffect(() => {
        const frame = window.requestAnimationFrame(() => window.requestAnimationFrame(() => {
            if (!target.current) return;
            const { min, max, measured } = limits(target.current, saved);
            if (measured) moveTo(inside(saved, min, max));
        }));
        const move = (event: MouseEvent) => {
            const current = drag.current;
            if (!current) return;
            const point = { x: current.origin.x + event.clientX - current.mouse.x, y: current.origin.y + event.clientY - current.mouse.y };
            moveTo(inside(point, current.min, current.max));
        };
        const up = () => { drag.current = null; };
        window.addEventListener("mousemove", move);
        window.addEventListener("mouseup", up);
        return () => {
            window.cancelAnimationFrame(frame);
            window.removeEventListener("mousemove", move);
            window.removeEventListener("mouseup", up);
        };
    }, []);

    const start = (event: ReactMouseEvent) => {
        if (!target.current) return;
        const { min, max } = limits(target.current, saved);
        drag.current = { mouse: { x: event.clientX, y: event.clientY }, origin: saved, min, max };
    };

    return { target, start, style: { transform: `translate(${position.x}px, ${position.y}px)` } };
};
