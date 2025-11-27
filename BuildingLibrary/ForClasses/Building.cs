namespace BuildingLibrary
{
    public class Building
    {
        private static int lastBuildingNumber = 0;

        private int buildingNumber;
        private double height;
        private int floors;
        private int apartments;
        private int entrances;
        internal Building()
        {
            buildingNumber = GenerateBuildingNumber();
        }

        // Дополнительный конструктор для удобства (тоже internal)
        internal Building(double height, int floors, int apartments, int entrances) : this()
        {
            this.height = height;
            this.floors = floors;
            this.apartments = apartments;
            this.entrances = entrances;
        }

        private static int GenerateBuildingNumber()
        {
            lastBuildingNumber++;
            return lastBuildingNumber;
        }

        // Методы доступа (Get/Set)
        public void SetHeight(double Height) => height = Height;
        public void SetFloors(int Floors) => floors = Floors;
        public void SetApartments(int Apartments) => apartments = Apartments;
        public void SetEntrances(int Entrances) => entrances = Entrances;

        public int GetBuildingNumber() => buildingNumber;
        public double GetHeight() => height;
        public int GetFloors() => floors;
        public int GetApartments() => apartments;
        public int GetEntrances() => entrances;

        // Методы расчетов
        public double GetFloorHeight()
        {
            return floors > 0 ? height / floors : 0;
        }
        public int GetApartmentsPerEntrance()
        {
            return entrances > 0 ? apartments / entrances : 0;
        }
        public int GetApartmentsPerFloor()
        {
            return floors > 0 ? apartments / floors : 0;
        }

        public void PrintInfo()
        {
            Console.WriteLine($"--- Здание №{buildingNumber} ---");
            Console.WriteLine($"Высота: {height} м, Этажей: {floors}");
            Console.WriteLine($"Квартир: {apartments}, Подъездов: {entrances}");
            Console.WriteLine($"Высота этажа: {GetFloorHeight():F2} м");
            Console.WriteLine($"Квартир на этаже: {GetApartmentsPerFloor()}");
            Console.WriteLine(string.Empty);
        }
    }

}