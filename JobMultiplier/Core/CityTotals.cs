namespace JobMultiplier.Core
{
    public sealed class CityTotals
    {
        public int Buildings { get; private set; }

        public int JobsBefore { get; private set; }

        public int JobsAfter { get; private set; }

        public int Occupied { get; private set; }

        public int Outside { get; private set; }

        public int VacanciesUneducated { get; private set; }

        public int VacanciesEducated { get; private set; }

        public int UnemployedTotal { get; private set; }

        public int UnemployedUneducated { get; private set; }

        public int UnemployedEducated { get; private set; }

        public int VacanciesBefore => VacanciesUneducated + VacanciesEducated;

        public int VacanciesAfter => System.Math.Max(0, JobsAfter - Occupied);

        public void Add(WorkplaceReading reading, PreviewFigures preview)
        {
            WorkplaceCounts counts = reading.Counts;
            Buildings += counts.Buildings;
            JobsBefore += counts.Current;
            JobsAfter += preview.Total;
            Occupied += counts.Occupied;
            Outside += counts.Outside;
            VacanciesUneducated += counts.FreeUneducated;
            VacanciesEducated += counts.FreeEducated;
        }

        public void SetUnemployment(int total, UnemploymentTally split)
        {
            UnemployedTotal = total;
            UnemployedUneducated = split.Uneducated;
            UnemployedEducated = split.Educated;
        }
    }
}
