using System;

namespace Task5
{
    class Program
    {
        static void Main(string[] args)
        {
            Random random = new Random();
            int arraySize = Convert.ToInt32(Console.ReadLine());
            int[] numbers = new int[arraySize];
            for (int i = 0; i < arraySize; i++)
            {
                numbers[i] = random.Next(1, 100);
            }
            for (int i = 0; i < arraySize; i++)
            {
                for (int j = 0; j < arraySize; j++)
                {
                    if (numbers[i] < numbers[j])
                    {
                        int temp = numbers[i];
                        numbers[i] = numbers[j];
                        numbers[j] = temp;
                    }
                }
            }
            for (int i = 0; i < arraySize; i++)
            {
                Console.Write(numbers[i] + " ");
            }
            Console.WriteLine();
            for (int i = arraySize - 1; i >= 0; i--)
            {
                for (int j = 0; j < arraySize; j++)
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
