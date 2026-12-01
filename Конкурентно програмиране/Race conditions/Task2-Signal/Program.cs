using System;
using System.Threading;

class Program
{
    static AutoResetEvent autoResetEvent = new AutoResetEvent(false);

    static void DoWork()
    {
        Thread.Sleep(3000);
        Console.WriteLine("Работата е приключена!");

        // Изпращаме сигнал към основната нишка
        autoResetEvent.Set();
    }

    static void Main()
    {
        Thread worker = new Thread(DoWork);
        worker.Start();

        // Основната нишка чака сигнал
        autoResetEvent.WaitOne();

        Console.WriteLine("Основната нишка продължава!");

        worker.Join();
        autoResetEvent.Dispose();
    }
}
