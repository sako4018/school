using System;
using System.Threading;

class Program
{
    static int counter = 0;
    static object locker = new object();

    static void Increase()
    {
        for (int i = 0; i < 1000; i++)
        {
            lock (locker)
            {
                counter++;
            }
        }
    }

    static void Main()
    {
        Thread t1 = new Thread(Increase);
        Thread t2 = new Thread(Increase);

        t1.Start();
        t2.Start();

        // Изчакваме и двете нишки да приключат
        t1.Join();
        t2.Join();

        Console.WriteLine("Counter = " + counter);
    }
}
