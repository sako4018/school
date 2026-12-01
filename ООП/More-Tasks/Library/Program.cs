using System;
using System.Collections.Generic;

class Book
{
    private string _title;
    private string _author;
    private int _pages;
    private int _year;

    public string Title{get; private set;}
    public string Author{get; private set;}
    public int Pages{get; private set;}
    public int Year{get; private set;}

    
    public Book(string title, string author, int pages, int year)
    {
        Title = title;
        Author = author;
        Pages = pages;
        Year = year;
    }
}

class Library
{
    public List<Book> books = new List<Book>();

    public void AddBook(Book b)
    {
        if(b != null)
        books.Add(b);
    }

    public Book FindBook(string title)
    {
        foreach (Book b in books)
        {
            if(b.Title == title)
            {
                return b;
            }
        }
        return null;
    }

    public int GetTotalPages()
    {
        int totalCount = 0;
        foreach (Book b in books)
        {
            totalCount = b.Pages + totalCount;
        }
        return totalCount;
    }

    public Book GetOldestBook()
    {
        if(books.Count == 0)
        {
            return null;
        }
        Book oldest = books[0];
        foreach(Book book in books)
        {
            if(book.Year < oldest.Year)
            {
                oldest = book;
            }       
        }
        return oldest;
    }
}

class Program
{
    static void Main()
    {
        Library lib = new Library();
        lib.AddBook(new Book("Pod igoto", "Ivan Vazov", 500, 1894));
        lib.AddBook(new Book("Bai Ganyo", "Aleko", 300, 1895));

        Book found = lib.FindBook("Pod igoto");
        if (found != null)
        {
            Console.WriteLine("Found book: " + found.Title);
        }
        else
        {
            Console.WriteLine("Found book: none");
        }

        Console.WriteLine("Total pages: " + lib.GetTotalPages());

        Book oldest = lib.GetOldestBook();
        if (oldest != null)
        {
            Console.WriteLine("Oldest book: " + oldest.Title);
        }
        else
        {
            Console.WriteLine("Oldest book: none");
        }
    }
}
