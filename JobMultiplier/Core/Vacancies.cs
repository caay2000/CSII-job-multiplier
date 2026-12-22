namespace JobMultiplier.Core
{
    public static class Vacancies
    {
        public static int Of(int jobs, int occupied)
        {
            return System.Math.Max(0, jobs - occupied);
        }

        public static int UneducatedOf(int vacancies, int freeUneducated)
        {
            return System.Math.Min(vacancies, System.Math.Max(0, freeUneducated));
        }
    }
}
