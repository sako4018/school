using System;

namespace Task1
{
    class Program
    {
        static void Main(string[] args)
        {
            int rows = 3;
            int cols = 5;
            int[,] nums = new int[rows, cols];
            int value = 1;
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    nums[i, j] = value;
                    value++;
                    Console.Write(nums[i, j] + " ");
                }
                Console.WriteLine();
            }
            Console.WriteLine();
 
        }
    }
}
 