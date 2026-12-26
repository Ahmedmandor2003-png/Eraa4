
using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        // 1. Duplicate numbers
        try
        {
            Console.Write("Enter integers separated by spaces: ");
            CheckDuplicates(Console.ReadLine() ?? "");
            Console.WriteLine("No duplicates found.");
        }
        catch (FormatException)
        {
            Console.WriteLine("Error: please enter integers only.");
        }
        catch (OverflowException)
        {
            Console.WriteLine("Error: number is too large or too small.");
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }

        // 2. Vowels
        try
        {
            Console.Write("Enter a string: ");
            CheckVowels(Console.ReadLine() ?? "");
            Console.WriteLine("The string contains vowels.");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }

    static void CheckDuplicates(string input)
    {
        var numbers = new HashSet<int>();

        foreach (var part in input.Split(' ', StringSplitOptions.RemoveEmptyEntries))
        {
            int number = int.Parse(part);

            if (!numbers.Add(number))
                throw new InvalidOperationException($"Duplicate number: {number}");
        }
    }

    static void CheckVowels(string text)
    {
        if (text.IndexOfAny("aeiouAEIOU".ToCharArray()) == -1)
            throw new ArgumentException("The string does not contain any vowels.");
    }
}
