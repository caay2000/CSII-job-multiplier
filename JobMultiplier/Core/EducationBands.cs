namespace JobMultiplier.Core
{
    public static class EducationBands
    {
        public const int FirstEducated = 2;

        public static bool IsEducated(int educationLevel)
        {
            return educationLevel >= FirstEducated;
        }
    }
}
