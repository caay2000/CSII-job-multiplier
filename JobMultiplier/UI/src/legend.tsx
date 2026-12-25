import { Scrollable } from "cs2/ui";
import { c } from "./window-style";

const SECTIONS: { title: string; entries: [string, string][] }[] = [
    {
        title: "City bar",
        entries: [
            ["City jobs", "All jobs in the city, now to after Apply, with the change below."],
            ["Occupied", "Jobs that have a worker now. The factors do not change it."],
            ["From outside", "Occupied jobs held by commuters who live outside the city."],
            ["Vacancies", "Free jobs (jobs minus occupied), now to after Apply."],
            ["Vacancies without / with studies", "The same free jobs split by the education they ask for. Jobs that need studies attract commuters from outside; the others do not."],
            ["Unemployed residents", "Residents without a job now, split by education. It is not forecast: it depends on how the city reacts."],
        ],
    },
    {
        title: "Sidebar",
        entries: [
            ["Percentage", "The factor of the category. A dash and a number mean that many rows have their own value."],
            ["Green or red number", "Jobs added or removed in that category once the factors are applied. Nothing is shown when there is no change."],
            ["All categories", "The same change for the whole city."],
        ],
    },
    {
        title: "Totals and table",
        entries: [
            ["Game max", "Jobs the building can hold according to the game's own calculation. For companies it is the larger of that and their original jobs."],
            ["Current", "Jobs it has now. It can be above the max: the game does not enforce the max in warehouses, extractors and shops."],
            ["Occupied", "Current jobs that have a worker."],
            ["Outside", "Occupied jobs held by commuters from outside the city."],
            ["Factor", "Percentage applied to the row. 100% is vanilla. Inherited rows use the category value; a custom value overrides it and Reset clears it."],
            ["Multiplied", "Jobs after the factor: Game max times the factor. Schools with fewer students than seats are scaled the same way."],
            ["Fixed (CC)", "Jobs of companies pinned with Change Company. They are never touched and count as they are."],
            ["Total", "Multiplied plus Fixed: the jobs after Apply."],
            ["Change", "Total minus Current, in jobs and in percent of Current. Green adds jobs, red removes them. Lowering a factor makes the game fire the extra workers."],
        ],
    },
];

export const Legend = () => (
    <Scrollable style={c.legend} vertical trackVisibility="scrollable">
        <div style={c.legendContent}>
            {SECTIONS.map((section) => (
                <div key={section.title}>
                    <div style={c.legendTitle}>{section.title}</div>
                    {section.entries.map(([term, text]) => (
                        <div key={term} style={c.legendRow}>
                            <span style={c.legendTerm}>{term}</span>
                            <span style={c.legendText}>{text}</span>
                        </div>
                    ))}
                </div>
            ))}
        </div>
    </Scrollable>
);
