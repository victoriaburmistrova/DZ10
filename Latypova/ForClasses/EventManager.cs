
namespace StudentEventsTask
{
    class EventManager
    {
        private readonly string FilePath;
        private List<Student> students;
        private Random random;
        public EventManager()
        {
            // Получаем путь к папке, где лежит .exe
            string baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
            FilePath = Path.Combine(baseDirectory, "students.txt");
            students = new List<Student>();
            random = new Random();
        }
        public void LoadStudents()
        {
            // Если файла нет, создаем его с данными по умолчанию
            if (!File.Exists(FilePath))
            {
                string[] defaultData = 
                {
                    "Иванов;ИСиТ-21;0",
                    "Петров;ИСиТ-21;4",
                    "Сидоров;ПОИТ-21;1",
                    "Кузнецов;ПОИТ-21;0",
                    "Смирнов;ИСиТ-21;3",
                    "Попов;ПОИТ-21;0"
                };
                File.WriteAllLines(FilePath, defaultData);
                Console.WriteLine("Файл базы данных не найден. Создан новый файл: " + FilePath);
            }
            string[] lines = File.ReadAllLines(FilePath);
            students.Clear();
            foreach (string line in lines)
            {
                // Пропускаем пустые строки, если они есть
                if (string.IsNullOrWhiteSpace(line)) continue;
                string[] parts = line.Split(';');
                if (parts.Length >= 2)
                {
                    string name = parts[0];
                    string group = parts[1];
                    int missedEvents = 0;
                    if (parts.Length > 2)
                    {
                        int.Parse(parts[2]); // Считываем существующие пропуски
                        missedEvents = int.Parse(parts[2]);
                    }
                    Student newStudent = new Student(name, group, missedEvents);
                    students.Add(newStudent);
                }
            }
            Console.WriteLine($"Успешно загружено {students.Count} студентов.");
        }
        public void SaveStudents()
        {
            List<string> linesToSave = new List<string>();
            foreach (Student student in students)
            {
                // Формируем строку для записи
                string line = $"{student.Name};{student.Group};{student.MissedEventsCount}";
                linesToSave.Add(line);
            }
            File.WriteAllLines(FilePath, linesToSave.ToArray());
            Console.WriteLine("Данные о студентах (и их пропусках) обновлены в файле.");
        }
        public void CreateEvent(string eventName, int participantsCount)
        {
            if (participantsCount > students.Count)
            {
                Console.WriteLine("Ошибка: Недостаточно студентов в базе.");
                return;
            }
            List<Student> selectedStudents = new List<Student>();
            // Копия списка, из которой будем выбирать, чтобы не портить основной список
            List<Student> candidatesPool = new List<Student>(students);
            Console.WriteLine($"\n--- Выбор участников для '{eventName}' ---");
            for (int i = 0; i < participantsCount; i++)
            {
                Student selected = GetWeightedRandomStudent(candidatesPool);
                selectedStudents.Add(selected);
                candidatesPool.Remove(selected); // Удаляем, чтобы не выбрать одного и того же дважды
                Console.WriteLine($"Выбран: {selected.Name} (Пропусков подряд: {selected.MissedEventsCount})");
            }
            // Обновляем счетчики: кто пошел - обнуляем, кто не пошел - плюсуем
            UpdateStatistics(selectedStudents);
            // Сохраняем само мероприятие
            SaveEventToFile(eventName, selectedStudents);
        }
        private Student GetWeightedRandomStudent(List<Student> candidates)
        {
            Dictionary<Student, int> weightsMap = new Dictionary<Student, int>();
            int totalWeight = 0;
            foreach (Student s in candidates)
            {
                int weight = 1;

                // если пропустил 3 и более раз, вероятность возрастает в 10 раз
                if (s.MissedEventsCount >= 3)
                {
                    weight = 10;
                }
                weightsMap.Add(s, weight);
                totalWeight += weight;
            }
            // Бросаем "кубик" от 0 до суммы всех весов
            int randomValue = random.Next(0, totalWeight);
            int currentSum = 0;

            foreach (KeyValuePair<Student, int> pair in weightsMap)
            {
                currentSum += pair.Value;
                if (randomValue < currentSum)
                {
                    return pair.Key; 
                }
            }
            return candidates.Last(); 
        }
        private void UpdateStatistics(List<Student> participants)
        {
            foreach (Student student in students)
            {
                if (participants.Contains(student))
                {
                    student.MissedEventsCount = 0;
                }
                else
                {
                    student.MissedEventsCount++;
                }
            }
        }
        private void SaveEventToFile(string eventName, List<Student> participants)
        {
            string fileName = $"{eventName}.txt";
            // Путь делаем рядом с программой
            string fullPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, fileName);
            using (StreamWriter writer = new StreamWriter(fullPath))
            {
                writer.WriteLine($"Мероприятие: {eventName}");
                writer.WriteLine($"Дата проведения: {DateTime.Now}");
                writer.WriteLine($"Всего участников: {participants.Count}");
                writer.WriteLine("------------------------------------------");
                foreach (Student student in participants)
                {
                    writer.WriteLine($"{student.Name} (Группа: {student.Group})");
                }
            }
            Console.WriteLine($"Список участников сохранен в файл: {fileName}");
        }
        public void PrintAllStudents()
        {
            Console.WriteLine("\nТекущее состояние базы студентов:");
            foreach (Student student in students)
            {
                Console.WriteLine(student);
            }
        }
    }
}