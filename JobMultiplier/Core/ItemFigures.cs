namespace JobMultiplier.Core
{
    public sealed class ItemFigures
    {
        public int Buildings { get; private set; }

        public int GameMax { get; private set; }

        public int Current { get; private set; }

        public int Occupied { get; private set; }

        public int Outside { get; private set; }

        public int Fixed { get; private set; }

        public int Multiplied { get; private set; }

        public int Total => Multiplied + Fixed;

        public void Add(WorkplaceReading reading, PreviewFigures preview)
        {
            WorkplaceCounts counts = reading.Counts;
            Buildings += counts.Buildings;
            GameMax += counts.GameMax;
            Current += counts.Current;
            Occupied += counts.Occupied;
            Outside += counts.Outside;
            Fixed += preview.Fixed;
            Multiplied += preview.Multiplied;
        }
    }
}
