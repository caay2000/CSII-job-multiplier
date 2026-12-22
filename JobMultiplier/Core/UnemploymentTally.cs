namespace JobMultiplier.Core
{
    public sealed class UnemploymentTally
    {
        public int Educated { get; private set; }

        public int Uneducated { get; private set; }

        public int Total => Educated + Uneducated;

        public void Add(int educationLevel)
        {
            if (EducationBands.IsEducated(educationLevel))
            {
                Educated++;
            }
            else
            {
                Uneducated++;
            }
        }
    }
}
