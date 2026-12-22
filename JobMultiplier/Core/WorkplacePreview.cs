namespace JobMultiplier.Core
{
    public static class WorkplacePreview
    {
        public static PreviewFigures Of(WorkplaceReading reading, int factorPercent)
        {
            WorkplaceCounts counts = reading.Counts;
            if (counts.IsFixed)
            {
                return new PreviewFigures(0, counts.Current);
            }
            if (reading.Kind == WorkplaceKind.Service && counts.ScaledMax.HasValue && (factorPercent != FactorRules.Neutral || counts.ScaledMax.Value != counts.GameMax))
            {
                return new PreviewFigures(counts.ScaledMax.Value, 0);
            }
            if (factorPercent == FactorRules.Neutral || (reading.Kind == WorkplaceKind.Company && counts.GameMax <= 0))
            {
                return new PreviewFigures(counts.Current, 0);
            }
            int target = reading.Kind == WorkplaceKind.Company
                ? WorkerTargets.CompanyTarget(counts.GameMax, factorPercent)
                : WorkerTargets.ServiceTarget(counts.GameMax, factorPercent);
            return new PreviewFigures(target, 0);
        }
    }
}
