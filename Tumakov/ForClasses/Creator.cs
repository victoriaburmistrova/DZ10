
class Creator
{
    private static Dictionary<int, Building> buildingsTable = new Dictionary<int, Building>();

    private Creator() { }

    public static Building CreateBuild()
    {
        Building building = new Building();
        buildingsTable.Add(building.GetBuildingNumber(), building);
        return building;
    }

    public static Building CreateBuild(double height, int floors, int apartments, int entrances)
    {
        Building building = new Building(height, floors, apartments, entrances);
        buildingsTable.Add(building.GetBuildingNumber(), building);
        return building;
    }
    public static void RemoveBuild(int buildingNumber)
    {
        if (buildingsTable.ContainsKey(buildingNumber))
        {
            buildingsTable.Remove(buildingNumber);
            Console.WriteLine($"Здание №{buildingNumber} удалено из реестра (снесенo).");
        }
        else
        {
            Console.WriteLine($"Ошибка: Здание №{buildingNumber} не найдено.");
        }
    }

    public static void PrintRegisteredBuildingsCount()
    {
        Console.WriteLine($"Всего зданий в реестре: {buildingsTable.Count}");
    }
}