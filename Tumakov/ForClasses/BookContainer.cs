class BookContainer
{
    private Book[] books;
    public BookContainer(Book[] books)
    {
        this.books = books;
    }
    public void SortBooks(BookComparer comparer)
    {
        Array.Sort(books, (a, b) => comparer(a, b));
    }
    public void PrintBooks()
    {
        foreach (Book book in books) Console.WriteLine(book);
        Console.WriteLine(string.Empty);
    }
}