

namespace BuildingLibrary
{
    public class Creator
    {
        private static Dictionary<int, Building> buildingsTable = new Dictionary<int, Building>();

        // Закрытый конструктор, чтобы нельзя было создать экземпляр Creator
        private Creator() { }

        // Фабричный метод 1: Создать пустое здание
        public static Building CreateBuild()
        {
            Building building = new Building();
            buildingsTable.Add(building.GetBuildingNumber(), building);
            return building;
        }

        // Фабричный метод 2 (Перегрузка): Создать здание с параметрами
        public static Building CreateBuild(double height, int floors, int apartments, int entrances)
        {
            Building building = new Building(height, floors, apartments, entrances);
            // Добавляем в хеш-таблицу
            buildingsTable.Add(building.GetBuildingNumber(), building);
            return building;
        }
        // Метод удаления здания по номеру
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

        // Cколько зданий в реестре (для проверки)
        public static void PrintRegisteredBuildingsCount()
        {
            Console.WriteLine($"Всего зданий в реестре: {buildingsTable.Count}");
        }
    }
}
