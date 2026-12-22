namespace JobMultiplier.Core
{
    public static class WaterStations
    {
        public const string ShipTag = "Transport:Ship";

        static readonly string[] s_Names =
        {
            "AstoriaFerryTerminal",
            "FerryTerminal01",
            "CargoHarborComplex01",
            "ContainerYard01",
            "ContainerYard02",
            "ContainerYard03"
        };

        public static bool IsNamed(string prefabName)
        {
            foreach (string name in s_Names)
            {
                if (name == prefabName)
                {
                    return true;
                }
            }
            return false;
        }
    }
}
