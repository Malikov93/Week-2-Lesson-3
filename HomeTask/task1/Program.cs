using System;

public class Book
{
    public string Title;
    public string Author;
    public int Year;

    public Book(string title, string author, int year)
    {
        Title = title;
        Author = author;
        Year = year;
    }

    public string GetInfo()
    {
        return $"Title: {Title}, Author: {Author}, Year: {Year}";
    }

    public bool IsPublishedRecently()
    {
        return Year > 2010;
    }
}

class Program
{
    static void Main()
    {
        Book book = new Book("Clean Code", "Robert Martin", 2015);

        Console.WriteLine(book.GetInfo());

        Console.WriteLine(book.IsPublishedRecently());
    }
}
