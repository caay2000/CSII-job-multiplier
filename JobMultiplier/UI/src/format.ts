export const count = (value: number) => value.toLocaleString("en-US");

export const pair = (before: number, after: number) => `${count(before)} to ${count(after)}`;
