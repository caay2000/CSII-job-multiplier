import { c } from "./window-style";
import { pair, count } from "./format";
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
    return (
        <div style={c.city}>
            {tiles.map(([label, value]) => (
                <div key={label} style={c.cityStat}>
                    <span style={c.cityLabel}>{label}</span>
                    <span style={c.cityValue}>{value}</span>
                </div>
            ))}
        </div>
    );
};
