using System;
using System.Collections.Generic;

namespace Task_03_07
{
    interface IAirplane_flight
    {
        int count { get; set; }
        void Count();
    }

    class Person
    {
        public string Name { get; set; }
        public string Destination { get; set; }
        public string Departure_date { get; set; }

        public Person(string name, string destination, string departureDate)
        {
            Name = name;
            Destination = destination;
            Departure_date = departureDate;
        }

        public override string ToString()
        {
            return Name + " -> " + Destination + ", " + Departure_date;
        }
    }

    class Paris<T> : IAirplane_flight where T : Person
    {
        private List<T> list = new List<T>();

        public int count
        {
            get { return list.Count; }
            set
            {
                if (value != list.Count)
                {
                    throw new InvalidOperationException("count can not be changed by hand.");
                }
            }
        }

        public void Add(T person)
        {
            if (person.Destination == "Paris")
            {
                list.Add(person);
            }
            else
            {
                Console.WriteLine("Unknown destination for Paris: " + person.Destination + " (" + person.Name + " is not added)");
            }
        }

        public T this[int index]
        {
            get { return list[index]; }
        }

        public void Count()
        {
            Console.WriteLine("Passengers count for Paris: " + list.Count);
        }
    }

    class Milano<T> : IAirplane_flight where T : Person
    {
        private List<T> list = new List<T>();

        public int count
        {
            get { return list.Count; }
            set
            {
                if (value != list.Count)
                {
                    throw new InvalidOperationException("count can not be changed by hand.");
                }
            }
        }

        public void Add(T person)
        {
            if (person.Destination == "Milano")
            {
                list.Add(person);
            }
            else
            {
                Console.WriteLine("Unknown destination for Milano: " + person.Destination + " (" + person.Name + " is not added)");
            }
        }

        public T this[int index]
        {
            get { return list[index]; }
        }

        public void Count()
        {
            Console.WriteLine("Passengers count for Milano: " + list.Count);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Paris<Person> paris = new Paris<Person>();
            Milano<Person> milano = new Milano<Person>();

            paris.Count();
            milano.Count();
            Console.WriteLine();

            paris.Add(new Person("Ivan Petrov", "Paris", "2026-12-01"));
            paris.Add(new Person("Maria Georgieva", "Paris", "2026-12-05"));
            milano.Add(new Person("Georgi Dimitrov", "Milano", "2026-12-03"));

            paris.Add(new Person("Stefan Iliev", "London", "2026-12-07"));
            milano.Add(new Person("Anna Koleva", "Paris", "2026-12-09"));
            Console.WriteLine();

            Console.WriteLine("Passengers for Paris:");
            for (int i = 0; i < paris.count; i++)
            {
                Console.WriteLine("  " + paris[i]);
            }
            paris.Count();
            Console.WriteLine();

            Console.WriteLine("Passengers for Milano:");
            for (int i = 0; i < milano.count; i++)
            {
                Console.WriteLine("  " + milano[i]);
            }
            milano.Count();
            Console.WriteLine();

            paris.Count();
            milano.Count();
            Console.WriteLine();

            try
            {
                paris.count = 10;
            }
            catch (InvalidOperationException e)
            {
                Console.WriteLine("Error: " + e.Message);
            }
        }
    }
}
