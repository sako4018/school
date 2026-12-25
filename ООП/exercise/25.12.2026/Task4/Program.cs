using System;

class Program
{
    static void Main()
    {
        int[] alphabet = new int[26];

        int[] vowels = { 97, 101, 105, 111, 117 };

        for (int i = 0; i < alphabet.Length; i++)
        {
            alphabet[i] = 97 + i;
        }

        foreach (int letter in alphabet)
        {
            if (Array.IndexOf(vowels, letter) == -1)
            {
                Console.Write((char)letter + " ");
            }
        }
    }
}