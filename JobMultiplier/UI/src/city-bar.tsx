import { c, tone } from "./window-style";
import { pair, count, percentChange, signed } from "./format";
import { CityStats } from "./window-bindings";

export const CityBar = ({ city }: { city: CityStats | null }) => {
    if (!city) return <div style={c.city} />;
    const tiles: [string, string][] = [
        ["City jobs", pair(city.jobsBefore, city.jobsAfter)],
        ["Occupied", count(city.occupied)],
        ["From outside", count(city.outside)],
        ["Vacancies", pair(city.vacanciesBefore, city.vacanciesAfter)],
        ["Vacancies without studies", pair(city.vacanciesUneducated, city.vacanciesUneducatedAfter)],
        ["Vacancies with studies", pair(city.vacanciesEducated, city.vacanciesEducatedAfter)],
        ["Unemployed residents", count(city.unemployed)],
        ["Unemployed without studies", count(city.unemployedUneducated)],
        ["Unemployed with studies", count(city.unemployedEducated)],
    ];
    const change = city.jobsAfter - city.jobsBefore;
    return (
        <div style={c.city}>
            {tiles.map(([label, value]) => (
                <div key={label} style={c.cityStat}>
                    <span style={c.cityLabel}>{label}</span>
                    <span style={c.cityValue}>{value}</span>
                    {label === "City jobs" && (
                        <span style={{ ...c.cityDelta, ...tone(change) }}>{`${signed(change)} ${percentChange(city.jobsBefore, city.jobsAfter)}`}</span>
                    )}
                </div>
            ))}
        </div>
    );
};
