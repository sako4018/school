using System;

namespace Task3
{
    class Program
    {
        static void Main(string[] args)
        {
            int arraySize = 10;
            int[] numsToAlphabet = new int[arraySize];
            for (int i = 0; i < arraySize; i += 2)
            {
                numsToAlphabet[i] = 65 + i;
                Console.WriteLine((char)numsToAlphabet[i]);
            }

            for (int i = arraySize - 1; i >= 0; i--)
            {
                for (int j = 0; j < arraySize; j++)
                {
                    if (numsToAlphabet[i] == numsToAlphabet[j])
                    {
                        Console.WriteLine((char)numsToAlphabet[i]);
                    }
                }
            }
        }
    }
}
