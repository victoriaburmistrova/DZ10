using BuildingLibrary;
class Program
{
    static void Main(string[] args)
    {
        //==================================================
        //=================== Домашнее задание 2 ===========
        //==================================================
        Building house1 = Creator.CreateBuild(50, 10, 40, 2);
        Building house2 = Creator.CreateBuild();
        house2.SetHeight(30);
        house2.SetFloors(5);
        house2.SetApartments(20);
        house2.SetEntrances(1);
        Building house3 = Creator.CreateBuild(100, 25, 200, 4);
        house1.PrintInfo();
        house2.PrintInfo();
        house3.PrintInfo();
        // Проверяем, что они в реестре
        Creator.PrintRegisteredBuildingsCount(); // Должно быть 3
        Console.WriteLine("Сносим здание №2...");
        Creator.RemoveBuild(house2.GetBuildingNumber());
        Creator.PrintRegisteredBuildingsCount();
    }
}

