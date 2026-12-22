namespace JobMultiplier.Core
{
    public readonly struct ServiceWorkers : System.IEquatable<ServiceWorkers>
    {
        public ServiceWorkers(int max, int minimumLimit)
        {
            Max = max;
            MinimumLimit = minimumLimit;
        }

        public int Max { get; }

        public int MinimumLimit { get; }

        public ServiceWorkers Scaled(int factorPercent)
        {
            return new ServiceWorkers(WorkerTargets.ServiceTarget(Max, factorPercent), WorkerTargets.ServiceTarget(MinimumLimit, factorPercent));
        }

        public bool Equals(ServiceWorkers other)
        {
            return Max == other.Max && MinimumLimit == other.MinimumLimit;
        }
    }
}
