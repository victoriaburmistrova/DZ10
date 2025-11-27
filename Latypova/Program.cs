using StudentEventsTask;

class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.InputEncoding = System.Text.Encoding.UTF8;
        //==================================================
        //=================== Упражнение 1 =================
        //==================================================
        Console.WriteLine("Упражнение 1");
        EventManager manager = new EventManager();
        manager.LoadStudents();
        string userChoice;
        do
        {
            Console.WriteLine("\n1. Показать список студентов");
            Console.WriteLine("2. Провести мероприятие");
            Console.WriteLine("3. Выход");
            Console.Write("Выберите действие: ");
            userChoice = Console.ReadLine();
            if (userChoice == "1")
            {
                manager.PrintAllStudents();
            }
            else if (userChoice == "2")
            {
                Console.Write("Введите название мероприятия: ");
                string eventName = Console.ReadLine();
                Console.Write("Введите количество участников: ");
                if (int.TryParse(Console.ReadLine(), out int count))
                {
                    manager.CreateEvent(eventName, count);
                    manager.SaveStudents();
                }
                else
                {
                    Console.WriteLine("Некорректное число.");
                }
            }
        }
        while (userChoice != "3");
        //==================================================
        //=================== Упражнение 2 =================
        //==================================================
        Console.WriteLine("Упражнение 2");
        List<Person> people = new List<Person>()
        {
                new Person("Алексей", "Спорт"),
                new Person("Мария", "Сериалы"),
                new Person("Дмитрий", "Музыка"),
                new Person("Елена", "Спорт")
        };
        List<Event> availableEvents = new List<Event>()
        {
                new Event("Финал Чемпионата Мира по футболу", "Спорт"),
                new Event("Концерт группы Rammstein", "Музыка"),
                new Event("Выход нового сезона 'Игры Престолов'", "Сериалы"),
                new Event("Выставка современного искусства", "Искусство")
        };
        bool isRunning = true;
        do
        {
            Console.WriteLine("--- Афиша событий ---");
            for (int i = 0; i < availableEvents.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {availableEvents[i].Title} (Категория: {availableEvents[i].Category})");
            }
            Console.WriteLine("0. Выход");
            Console.Write("Выберите событие, чтобы объявить его (введите номер): ");
            string input = Console.ReadLine();
            if (input == "0")
            {
                isRunning = false;
            }
            else if (int.TryParse(input, out int choice) && choice > 0 && choice <= availableEvents.Count)
            {
                Event selectedEvent = availableEvents[choice - 1];
                Console.WriteLine($"\n--- Объявлено событие: {selectedEvent.Title} ---");
                bool anyoneReacted = false;
                foreach (Person person in people)
                {
                    if (person.Hobby == selectedEvent.Category)
                    {
                        person.ReactToEvent(selectedEvent.Title);
                        anyoneReacted = true;
                    }
                }
                if (!anyoneReacted)
                {
                    Console.WriteLine("Никого из ваших знакомых это событие не заинтересовало.");
                }
            }
            else
            {
                Console.WriteLine("Некорректный ввод.");
            }
        }
        while (isRunning);
    }
}