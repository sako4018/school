using System;
using System.Collections.Generic;
class Book
{
    public string Title { get; set; }
    public bool IsBorrowed { get; set; }
    public Book(string title)
    {
        Title = title;
        IsBorrowed = false;
    }
}
class Library
{
    private List<Book> books = new List<Book>();
    private Book FindBook(string title)
    {
        foreach (Book b in books)
        {
            if (b.Title.ToLower() == title.ToLower())
            {
                return b;
            }
        }
        return null;
    }
    public void AddBook(string title)
    {
        if (FindBook(title) != null)
            Console.WriteLine("Book already exists.");
        else
            books.Add(new Book(title));
    }
    public void BorrowBook(string title)
    {
        Book book = FindBook(title);
        if (book == null)
        {
            Console.WriteLine("Book not found.");
            return;
        }
        if (book.IsBorrowed)
        {
            Console.WriteLine("This book is already borrowed.");
            return;
        }
        book.IsBorrowed = true;
        Console.WriteLine($"You borrowed '{book.Title}'.");
    }
    public void ReturnBook(string title)
    {
        Book book = FindBook(title);
        if (book == null)
        {
            Console.WriteLine("Book not found.");
            return;
        }
        if (!book.IsBorrowed)
        {
            Console.WriteLine("This book was not borrowed.");
            return;
        }
        book.IsBorrowed = false;
        Console.WriteLine($"Returned '{book.Title}'.");
    }
    public void ShowAvailable()
    {
        Console.WriteLine("Available books:");
        foreach (Book b in books)
        {
            if (b.IsBorrowed == false)
            {
                Console.WriteLine(b.Title);
            }
        }
    }
    public void SortBooks()
    {
        for (int i = 0; i < books.Count - 1; i++)
        {
            for (int j = 0; j < books.Count - 1 - i; j++)
            {
                if (string.Compare(books[j].Title, books[j + 1].Title, true) > 0)
                {
                    Book temp = books[j];
                    books[j] = books[j + 1];
                    books[j + 1] = temp;
                }
            }
        }
    }
}
class Program
{
    static void Main()
    {
        Library lib = new Library();
        lib.AddBook("1984");
        lib.AddBook("The Hobbit");
        lib.AddBook("Dune");
        lib.BorrowBook("dune");
        lib.ReturnBook("1984");
        lib.ShowAvailable();
        lib.SortBooks();
        lib.ShowAvailable();
    }
}
