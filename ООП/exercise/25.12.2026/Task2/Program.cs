using System;

namespace Task2
{
    class Program
    {
        static void Main(string[] args)
        {
            int arraySize = 11;
            int[] numbers = new int[arraySize];
            for (int i = 0; i < arraySize; i++)
            {
                numbers[i] = (int)Math.Pow(2, i);
                Console.Write(numbers[i] + " ");
            }
            Console.WriteLine(" ");

            for(int i = arraySize - 1; i >= 0; i--)
            {
                for(int j = 0; j < arraySize; j++)
                {
                    if (numbers[i] == numbers[j])
                    {
                        Console.Write(numbers[i] + " ");
                    }
                }
            }
        }
    }
}
