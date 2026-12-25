import { CSSProperties } from "react";

export const WIDTH = { tag: 64, number: 74, factor: 172, change: 118, cellMargin: 6 };

const LINE = "1rem solid rgba(255,255,255,0.08)";
const MUTED = "#a9b6c8";
const SECTION = "#8fa0b8";
const TITLE = "#7cc6ff";
const DARK = "rgba(0,0,0,0.45)";
const BLUE_SOFT = "rgba(61,143,224,0.14)";
const SELECTED = "rgba(61,143,224,0.35)";
const GRADIENT = "linear-gradient(to bottom, #55aef5, #2f7fd0)";
const SOFT = "rgba(255,255,255,0.07)";
const TEXT = "#f2f5f9";

export const cell = (width: number): CSSProperties => ({ width: `${width}rem`, flex: "none", marginLeft: `${WIDTH.cellMargin}rem`, textAlign: "right", whiteSpace: "nowrap" });
export const nameCell: CSSProperties = { flex: 1, minWidth: 0, display: "flex", flexDirection: "row", alignItems: "center" };

export const c: Record<string, CSSProperties> = {
    window: {
        position: "fixed", left: "20rem", top: "90rem", width: "1360rem", height: "820rem", maxWidth: "calc(100vw - 40rem)", maxHeight: "calc(100vh - 250rem)",
        display: "flex", flexDirection: "column", pointerEvents: "auto", color: TEXT, fontSize: "14rem",
        backgroundColor: "rgba(20,28,43,0.96)", border: LINE, borderRadius: "6rem", boxShadow: "0 8rem 30rem rgba(0,0,0,0.45)",
    },
    header: { position: "relative", cursor: "move", display: "flex", justifyContent: "center", alignItems: "center", height: "52rem", flex: "none", borderBottom: LINE },
    title: { fontSize: "20rem", fontWeight: 800, letterSpacing: "1.5rem", textTransform: "uppercase", color: TITLE },
    close: { position: "absolute", right: "10rem", top: "10rem", width: "28rem", height: "28rem", padding: 0, background: "transparent", border: "none" },
    closeIcon: { width: "100%", height: "100%", backgroundColor: TEXT, maskSize: "100% 100%" },
    city: { flex: "none", display: "flex", flexWrap: "wrap", padding: "10rem 16rem", borderBottom: LINE, backgroundColor: BLUE_SOFT },
    cityStat: { display: "flex", flexDirection: "column", width: "19.5%", paddingBottom: "6rem" },
    cityLabel: { fontSize: "11rem", letterSpacing: "1rem", textTransform: "uppercase", color: SECTION },
    cityValue: { fontSize: "18rem", fontWeight: 700 },
    cityDelta: { fontSize: "13rem", fontWeight: 700 },
    totalDelta: { fontSize: "12rem", fontWeight: 700 },
    percent: { fontSize: "12rem", fontWeight: 400, marginLeft: "4rem" },
    columns: { flex: 1, minHeight: 0, display: "flex", flexDirection: "row" },
    side: { width: "230rem", flex: "none", display: "flex", flexDirection: "column", padding: "12rem 10rem", borderRight: LINE },
    sideList: { flex: 1, minHeight: 0 },
    sideContent: { display: "flex", flexDirection: "column" },
    catButton: { display: "flex", flexDirection: "row", alignItems: "center", height: "44rem", flex: "none", padding: "0 10rem", marginBottom: "4rem", border: "none", borderRadius: "3rem", background: "transparent", color: TEXT, textAlign: "left" },
    catButtonOn: { backgroundColor: SELECTED },
    catIcon: { width: "24rem", height: "24rem", flex: "none", marginRight: "10rem" },
    catName: { flex: 1, fontWeight: 700 },
    catFactor: { color: MUTED, fontSize: "12rem", flex: "none" },
    catFigures: { flex: "none", display: "flex", flexDirection: "column", alignItems: "flex-end" },
    catChange: { fontSize: "12rem", fontWeight: 700 },
    sideTotal: { flex: "none", display: "flex", flexDirection: "column", padding: "10rem 10rem 12rem", borderTop: LINE },
    sideTotalLabel: { fontSize: "11rem", letterSpacing: "1rem", textTransform: "uppercase", color: SECTION },
    sideTotalValue: { fontSize: "18rem", fontWeight: 700 },
    note: { marginTop: "auto", color: MUTED, fontSize: "12rem", lineHeight: "17rem" },
    main: { flex: 1, minWidth: 0, display: "flex", flexDirection: "column" },
    all: { display: "flex", flexDirection: "row", alignItems: "center", padding: "14rem 16rem", borderBottom: LINE },
    allText: { flex: 1, minWidth: 0, display: "flex", flexDirection: "column" },
    allTitle: { fontSize: "18rem", fontWeight: 700 },
    allSub: { color: MUTED, fontSize: "12rem" },
    totals: { flex: "none", display: "flex", flexDirection: "row", padding: "10rem 16rem", borderBottom: LINE, backgroundColor: DARK },
    totalStat: { flex: "1 1 0", minWidth: 0, marginRight: "8rem", display: "flex", flexDirection: "column" },
    totalLabel: { fontSize: "11rem", letterSpacing: "1rem", textTransform: "uppercase", color: SECTION },
    totalValue: { fontSize: "18rem" },
    head: { flex: "none", display: "flex", flexDirection: "row", alignItems: "center", padding: "8rem 38rem 0 22rem", fontSize: "11rem", letterSpacing: "1rem", textTransform: "uppercase", color: SECTION },
    list: { flex: 1, minHeight: 0 },
    listContent: { padding: "0 16rem 12rem" },
    groupTitle: { margin: "14rem 0 6rem", fontSize: "12rem", letterSpacing: "1rem", textTransform: "uppercase", color: SECTION },
    row: { display: "flex", flexDirection: "row", alignItems: "center", height: "38rem", padding: "0 6rem", borderRadius: "3rem" },
    rowIcon: { width: "24rem", height: "24rem", flex: "none", marginRight: "10rem" },
    rowLabel: { flex: 1, minWidth: 0, overflow: "hidden", textOverflow: "ellipsis", whiteSpace: "nowrap" },
    tag: { width: `${WIDTH.tag}rem`, flex: "none", marginLeft: `${WIDTH.cellMargin}rem`, textAlign: "right", fontSize: "12rem", color: MUTED },
    tagCustom: { color: "#6bdc7a" },
    bold: { fontWeight: 700 },
    up: { color: "#6bdc7a" },
    down: { color: "#ff8a7a" },
    flat: { color: MUTED },
    outside: { color: "#c9a7ff" },
    fixed: { color: "#fbbf77" },
    factorCell: { ...cell(WIDTH.factor), display: "flex", flexDirection: "row", alignItems: "center", justifyContent: "flex-end" },
    stepper: { display: "flex", flexDirection: "row", alignItems: "center" },
    stepButton: { width: "28rem", height: "28rem", flex: "none", border: "none", borderRadius: "4rem", background: SOFT, color: TEXT, fontWeight: 700 },
    stepInput: { width: "64rem", height: "28rem", flex: "none", marginLeft: "4rem", marginRight: "4rem", textAlign: "center", border: "1rem solid rgba(255,255,255,0.22)", borderRadius: "4rem", backgroundColor: "rgba(0,0,0,0.3)", color: TEXT, fontSize: "14rem" },
    stepInputMuted: { color: MUTED },
    resetButton: { width: "40rem", height: "28rem", flex: "none", marginLeft: "4rem", border: "none", background: "transparent", color: TEXT, fontSize: "12rem" },
    resetHidden: { width: "40rem", height: "28rem", flex: "none", marginLeft: "4rem", visibility: "hidden" },
    foot: { flex: "none", display: "flex", flexDirection: "row", alignItems: "center", padding: "10rem 16rem", borderTop: LINE },
    status: { flex: 1, minWidth: 0, color: MUTED, fontSize: "13rem" },
    footButton: { height: "36rem", flex: "none", marginLeft: "10rem", padding: "0 16rem", border: "none", borderRadius: "4rem", background: SOFT, color: TEXT, fontWeight: 700 },
    applyButton: { height: "36rem", flex: "none", marginLeft: "10rem", padding: "0 16rem", border: "none", borderRadius: "4rem", backgroundImage: GRADIENT, color: TEXT, fontWeight: 700 },
    applyDisabled: { opacity: 0.45 },
    legend: { flex: 1, minHeight: 0 },
    legendContent: { padding: "8rem 16rem 12rem" },
    legendTitle: { margin: "12rem 0 6rem", fontSize: "12rem", letterSpacing: "1rem", textTransform: "uppercase", color: SECTION },
    legendRow: { display: "flex", flexDirection: "row", padding: "4rem 0" },
    legendTerm: { width: "190rem", flex: "none", fontWeight: 700, paddingRight: "12rem" },
    legendText: { flex: 1, minWidth: 0, color: MUTED, lineHeight: "18rem" },
};

export const tone = (value: number): CSSProperties => (value > 0 ? c.up : value < 0 ? c.down : c.flat);
