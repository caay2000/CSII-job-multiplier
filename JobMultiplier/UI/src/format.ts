export const count = (value: number) => value.toLocaleString("en-US");

export const pair = (before: number, after: number) => `${count(before)} to ${count(after)}`;

export const signed = (value: number) => (value > 0 ? `+${count(value)}` : value < 0 ? `-${count(-value)}` : "0");

export const percentChange = (before: number, after: number) => {
    if (before <= 0 || before === after) return "";
    const percent = ((after - before) / before) * 100;
    return `${percent > 0 ? "+" : "-"}${Math.abs(percent).toFixed(1)}%`;
};
