using System;
using System.Collections.Generic;

namespace Task1
{
    class Program
    {
        static void Main(string[] args)
        {
            List<Book> books = new List<Book>();
            books.Add(new Book("Under the Yoke", "Ivan Vazov"));
            books.Add(new Book("Tobacco", "Dimitar Dimov"));

            books[0].Take();
            books[0].Take();

            foreach (Book book in books)
            {
                book.Print();
            }

            books[0].Return();

            foreach (Book book in books)
            {
                book.Print();
            }
        }
    }
}
