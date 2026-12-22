import { CSSProperties } from "react";

const LINE = "1rem solid rgba(255,255,255,0.08)";
const MUTED = "#a9b6c8";
const SECTION = "#8fa0b8";
const TITLE = "#7cc6ff";
const DARK = "rgba(0,0,0,0.45)";
const BLUE_SOFT = "rgba(61,143,224,0.14)";
const SELECTED = "rgba(61,143,224,0.35)";
const GRADIENT = "linear-gradient(to bottom, #55aef5, #2f7fd0)";
const SOFT = "rgba(255,255,255,0.07)";
const NUM = { width: "90rem", flex: "none", textAlign: "right", fontVariantNumeric: "tabular-nums" } as CSSProperties;

export const ROW_COLUMNS = (services: boolean) =>
    `minmax(0,1fr) 74rem 90rem 90rem 90rem 90rem 208rem 90rem ${services ? "" : "90rem "}90rem`;

export const c: Record<string, CSSProperties> = {
    window: {
        position: "fixed", left: "20rem", top: "90rem", width: "1120rem", height: "800rem", maxHeight: "calc(100vh - 120rem)",
        display: "flex", flexDirection: "column", pointerEvents: "auto", color: "#f2f5f9", fontSize: "14rem",
        backgroundColor: "rgba(20,28,43,0.96)", border: LINE, borderRadius: "6rem", boxShadow: "0 8rem 30rem rgba(0,0,0,0.45)",
    },
    header: { position: "relative", display: "flex", justifyContent: "center", alignItems: "center", height: "52rem", flex: "none", borderBottom: LINE },
    title: { fontSize: "20rem", fontWeight: 800, letterSpacing: "1.5rem", textTransform: "uppercase", color: TITLE },
    close: { position: "absolute", right: "10rem", top: "10rem", width: "32rem", height: "32rem", padding: 0, background: "transparent", border: "none", color: "#fff", fontSize: "18rem" },
    city: { flex: "none", display: "grid", gridTemplateColumns: "repeat(5, minmax(0,1fr))", gap: "8rem 12rem", padding: "10rem 16rem", borderBottom: LINE, background: BLUE_SOFT },
    cityStat: { display: "flex", flexDirection: "column", gap: "2rem" },
    cityLabel: { fontSize: "11rem", letterSpacing: "1rem", textTransform: "uppercase", color: SECTION },
    cityValue: { fontSize: "18rem", fontWeight: 700, fontVariantNumeric: "tabular-nums" },
    columns: { flex: 1, minHeight: 0, display: "flex", flexDirection: "row" },
    side: { width: "230rem", flex: "none", display: "flex", flexDirection: "column", padding: "12rem 10rem", borderRight: LINE },
    catButton: { display: "flex", alignItems: "center", gap: "10rem", height: "44rem", padding: "0 10rem", marginBottom: "4rem", border: "none", borderRadius: "3rem", background: "transparent", color: "#f2f5f9", textAlign: "left", cursor: "pointer" },
    catButtonOn: { background: SELECTED },
    catIcon: { width: "24rem", height: "24rem", flex: "none" },
    catName: { flex: 1, fontWeight: 700 },
    catFactor: { color: MUTED, fontSize: "12rem" },
    note: { marginTop: "auto", color: MUTED, fontSize: "12rem", lineHeight: "17rem" },
    main: { flex: 1, minWidth: 0, display: "flex", flexDirection: "column" },
    all: { display: "flex", alignItems: "center", gap: "12rem", padding: "14rem 16rem", borderBottom: LINE },
    allTitle: { flex: 1, margin: 0, fontSize: "18rem", fontWeight: 700 },
    allSub: { display: "block", color: MUTED, fontSize: "12rem", fontWeight: 400 },
    totals: { display: "flex", gap: "28rem", padding: "10rem 16rem", borderBottom: LINE, background: DARK },
    totalStat: { fontSize: "11rem", letterSpacing: "1rem", textTransform: "uppercase", color: SECTION },
    totalValue: { display: "block", fontSize: "18rem", letterSpacing: 0, color: "#f2f5f9", fontVariantNumeric: "tabular-nums" },
    head: { display: "grid", gap: "10rem", padding: "8rem 22rem 0", fontSize: "11rem", letterSpacing: "1rem", textTransform: "uppercase", color: SECTION },
    list: { flex: 1, minHeight: 0, overflowY: "auto", padding: "0 16rem 12rem" },
    groupTitle: { margin: "14rem 0 6rem", fontSize: "12rem", letterSpacing: "1rem", textTransform: "uppercase", color: SECTION },
    row: { display: "grid", gap: "10rem", alignItems: "center", height: "38rem", padding: "0 6rem", borderRadius: "3rem" },
    rowName: { display: "flex", alignItems: "center", gap: "10rem", minWidth: 0 },
    rowIcon: { width: "24rem", height: "24rem", flex: "none" },
    rowLabel: { overflow: "hidden", textOverflow: "ellipsis", whiteSpace: "nowrap" },
    tag: { width: "74rem", textAlign: "right", fontSize: "12rem", color: MUTED },
    tagCustom: { color: "#6bdc7a" },
    num: NUM,
    numResult: { ...NUM, fontWeight: 700 },
    numUp: { color: "#6bdc7a" },
    numOutside: { color: "#c9a7ff" },
    numFixed: { color: "#fbbf77" },
    stepper: { display: "flex", alignItems: "center", gap: "4rem" },
    stepButton: { width: "30rem", height: "30rem", border: "none", borderRadius: "4rem", background: SOFT, color: "#f2f5f9", fontWeight: 700, cursor: "pointer" },
    stepInput: { width: "70rem", height: "30rem", textAlign: "center", border: "1rem solid rgba(255,255,255,0.22)", borderRadius: "4rem", background: "rgba(0,0,0,0.3)", color: "#f2f5f9", fontSize: "14rem" },
    resetButton: { width: "30rem", height: "30rem", border: "none", background: "transparent", color: "#f2f5f9", cursor: "pointer" },
    resetHidden: { width: "30rem", height: "30rem", visibility: "hidden" },
    foot: { flex: "none", display: "flex", alignItems: "center", gap: "10rem", padding: "10rem 16rem", borderTop: LINE },
    status: { flex: 1, color: MUTED, fontSize: "13rem" },
    footButton: { height: "36rem", padding: "0 16rem", border: "none", borderRadius: "4rem", background: SOFT, color: "#f2f5f9", fontWeight: 700, cursor: "pointer" },
    applyButton: { height: "36rem", padding: "0 16rem", border: "none", borderRadius: "4rem", backgroundImage: GRADIENT, color: "#f2f5f9", fontWeight: 700, opacity: 0.45, cursor: "not-allowed" },
};
