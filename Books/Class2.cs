using System;
public class Book
{
    string Title { get; set; }
    string Author { get; set; }
    int Year { get; set; }

    public Book(string title, string author, int year)
    {
        Title = title;
        Author = author;
        Year = year;
    }
    public void DisplayInfo()
    {
        int old = DateTime.Now.Year - Year;
        if (old < 20)
        {
            Console.WriteLine($"«{Title}» — {Author}, {Year}");
        }
        else
        {
            Console.WriteLine($"{Title} - {Author}, {Year} Cтарая");
        }
    }
}