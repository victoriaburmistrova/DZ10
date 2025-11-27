class Student
{
    public string Name { get; set; }
    public string Group { get; set; }
    public int MissedEventsCount { get; set; } // Сколько раз подряд пропустил

    public Student(string name, string group, int missedCount)
    {
        Name = name;
        Group = group;
        MissedEventsCount = missedCount;
    }

    public override string ToString()
    {
        return $"{Name} ({Group}) - Пропусков: {MissedEventsCount}";
    }
}

