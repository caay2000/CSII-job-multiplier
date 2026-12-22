namespace JobMultiplier.Core
{
    public readonly struct SchoolSeats
    {
        public SchoolSeats(int students, int capacity)
        {
            Students = students;
            Capacity = capacity;
        }

        public int Students { get; }

        public int Capacity { get; }
    }
}
