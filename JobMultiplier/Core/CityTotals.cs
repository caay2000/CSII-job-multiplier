namespace JobMultiplier.Core
{
    public sealed class CityTotals
    {
        public int Buildings { get; private set; }

        public int JobsBefore { get; private set; }

        public int JobsAfter { get; private set; }

        public int Occupied { get; private set; }

        public int Outside { get; private set; }

        public int VacanciesBefore { get; private set; }

        public int VacanciesAfter { get; private set; }

        public int VacanciesUneducated { get; private set; }

        public int VacanciesEducated => VacanciesBefore - VacanciesUneducated;

        public int VacanciesUneducatedAfter { get; private set; }

        public int VacanciesEducatedAfter => VacanciesAfter - VacanciesUneducatedAfter;

        public int UnemployedTotal { get; private set; }

        public int UnemployedUneducated { get; private set; }

        public int UnemployedEducated { get; private set; }

        public void Add(WorkplaceReading reading, PreviewFigures preview)
        {
            WorkplaceCounts counts = reading.Counts;
            int before = Vacancies.Of(counts.Current, counts.Occupied);
            Buildings += counts.Buildings;
            JobsBefore += counts.Current;
            JobsAfter += preview.Total;
            Occupied += counts.Occupied;
            Outside += counts.Outside;
            VacanciesBefore += before;
            VacanciesUneducated += Vacancies.UneducatedOf(before, counts.FreeUneducated);
            int after = Vacancies.Of(preview.Total, counts.Occupied);
            VacanciesAfter += after;
            int freeUneducatedAfter = counts.FreeUneducated + System.Math.Max(0, preview.Total - counts.Current);
            VacanciesUneducatedAfter += Vacancies.UneducatedOf(after, freeUneducatedAfter);
        }

        public void SetUnemployment(int total, UnemploymentTally split)
        {
            UnemployedTotal = total;
            UnemployedUneducated = split.Uneducated;
            UnemployedEducated = split.Educated;
        }
    }
}
