public delegate int BookComparer(Book b1, Book b2);
public class Book
{
    public string Title;
    public string Author;
    public string Publisher;
    public Book(string title, string author, string publisher)
    {
        Title = title;
        Author = author;
        Publisher = publisher;
    }
    public override string ToString()
    {
        return $"\"{Title}\" - {Author} ({Publisher})";
    }
}