using System;

namespace Task1
{
    class Book
    {
        public string Title;
        public string Author;
        public bool IsTaken;

        public Book(string title, string author)
        {
            Title = title;
            Author = author;
            IsTaken = false;
        }

        public void Take()
        {
            if (IsTaken)
            {
                Console.WriteLine(Title + " is already taken.");
            }
            else
            {
                IsTaken = true;
                Console.WriteLine("You took " + Title + ".");
            }
        }

        public void Return()
        {
            IsTaken = false;
            Console.WriteLine("You returned " + Title + ".");
        }

        public void Print()
        {
            string status = "free";
            if (IsTaken)
            {
                status = "taken";
            }

            Console.WriteLine(Title + " - " + Author + " (" + status + ")");
        }
    }
}
