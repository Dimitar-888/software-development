using System;

class Program
{
    static void Main(string[] args)
    {
        string[] testValues = { null, "", "   ", " Mira " };

        Console.WriteLine("--- Задача 1 ---");
        string nickname;

        for (int i = 0; i < testValues.Length; i++)
        {
            nickname = testValues[i];

            if (string.IsNullOrWhiteSpace(nickname))
            {
                Console.WriteLine("Името не е валидно.");
            }
            else
            {
                Console.WriteLine("Името е валидно.");
            }
        }

        Console.WriteLine("\n--- Задача 3 (тестови стойности) ---");
        for (int i = 0; i < testValues.Length; i++)
        {
            string input = testValues[i];
            string shown = NormalizeNickname(input) ?? "Няма име";
            Console.WriteLine(shown);
        }

        Console.Write("\nВъведи прякор: ");
        string userInput = Console.ReadLine();
        string userShown = NormalizeNickname(userInput) ?? "Няма име";
        Console.WriteLine(userShown);
    }

    static string NormalizeNickname(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }

        return value.Trim();
    }
}