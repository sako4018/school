using System;

namespace Task1
{
    class Program
    {
        static void Main(string[] args)
        {
            int arraySize = Convert.ToInt32(Console.ReadLine());
            int[] numbers = new int[arraySize];
            for (int i = 0; i <arraySize; i++)
            {
                numbers[i] = 5*i+2;
                Console.WriteLine(numbers[i]);
            }   
            Console.WriteLine("");

            Console.ReadKey();
        }
    }
}
