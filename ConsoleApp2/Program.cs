using System;

class Program
{
    static void Main()
    {
        Console.Write("Введите целое число: ");
        int number = int.Parse(Console.ReadLine());

        Console.Write("Введите заданную цифру: ");
        char digit = Console.ReadLine()[0];

        // 1. Проверяем, входит ли заданная цифра в число
        bool containsDigit = number.ToString().Contains(digit);
        Console.WriteLine(containsDigit
            ? $"Цифра {digit} входит в число {number}."
            : $"Цифра {digit} НЕ входит в число {number}.");

        // 2. Формируем новое число с цифрами в обратном порядке 
        string reversedStr = ReverseString(number.ToString());
        Console.WriteLine($"Число с цифрами в обратном порядке: {reversedStr}");

        // 3. Проверяем, является ли число числом Фибоначчи
        bool isFibo = IsFibonacci(number);
        Console.WriteLine(isFibo
            ? $"{number} является числом Фибоначчи."
            : $"{number} НЕ является числом Фибоначчи.");
    }

    static string ReverseString(string s)
    {
        char[] arr = s.ToCharArray();
        Array.Reverse(arr);
        return new string(arr);
    }

    static bool IsFibonacci(int n)
    {
        if (n < 0) return false;
        // Число n — число Фибоначчи, если одно из выражений является квадратом целого:
        // 5*n*n + 4 или 5*n*n - 4
        return IsPerfectSquare(5 * n * n + 4) || IsPerfectSquare(5 * n * n - 4);
    }

    static bool IsPerfectSquare(int x)
    {
        int s = (int)Math.Sqrt(x);
        return s * s == x;
    }
}
