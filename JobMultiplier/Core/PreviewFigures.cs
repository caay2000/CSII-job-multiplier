namespace JobMultiplier.Core
{
    public struct PreviewFigures
    {
        public PreviewFigures(int multiplied, int fixedWorkers)
        {
            Multiplied = multiplied;
            Fixed = fixedWorkers;
        }

        public int Multiplied { get; }

        public int Fixed { get; }

        public int Total => Multiplied + Fixed;
    }
}
