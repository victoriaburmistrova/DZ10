class Person
{
    public string Name;
    public string Hobby;
    public Person(string name, string hobby)
    {
        Name = name;
        Hobby = hobby;
    }
    public void ReactToEvent(string eventName)
    {
        Console.WriteLine($"[РЕАКЦИЯ] {Name}: Ого! {eventName}? Наконец-то! Я обожаю {Hobby}!");
    }
}