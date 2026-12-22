using System.Collections.Generic;
using JobMultiplier.Core;

namespace JobMultiplier.Systems
{
    public sealed class CityScan
    {
        public CityScan(List<WorkplaceReading> readings, List<string> unclassifiedCompanies, List<string> unclassifiedServices, int skipped, UnemploymentTally unemployment, int unemployedTotal, double scanMilliseconds)
        {
            Readings = readings;
            UnclassifiedCompanies = unclassifiedCompanies;
            UnclassifiedServices = unclassifiedServices;
            Skipped = skipped;
            Unemployment = unemployment;
            UnemployedTotal = unemployedTotal;
            ScanMilliseconds = scanMilliseconds;
        }

        public double ScanMilliseconds { get; }

        public IReadOnlyList<WorkplaceReading> Readings { get; }

        public IReadOnlyList<string> UnclassifiedCompanies { get; }

        public IReadOnlyList<string> UnclassifiedServices { get; }

        public int Skipped { get; }

        public UnemploymentTally Unemployment { get; }

        public int UnemployedTotal { get; }
    }
}
