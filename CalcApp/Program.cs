using System;

class Program
{
    static void Main()
    {
        double a = 0;
        double b = 0;

        while (true)
        {
            Console.WriteLine("\n=== МЕНЮ ===");
            Console.WriteLine("1. ввести А");
            Console.WriteLine("2. ввести В");
            Console.WriteLine("3. выполнить операцию \"+\"");
            Console.WriteLine("4. выполнить операцию \"-\"");
            Console.WriteLine("5. выполнить операцию \"*\"");
            Console.WriteLine("6. выполнить операцию \"/\"");
            Console.WriteLine("0. выход");
            Console.Write("Выберите пункт: ");

            string? choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    Console.Write("Введите А: ");
                    if (double.TryParse(Console.ReadLine(), out double parsedA))
                    {
                        a = parsedA;
                        Console.WriteLine($"А = {a}");
                    }
                    else
                    {
                        Console.WriteLine("Ошибка: введите корректное число.");
                    }
                    break;
                case "2":
                    Console.Write("Введите В: ");
                    if (double.TryParse(Console.ReadLine(), out double parsedB))
                    {
                        b = parsedB;
                        Console.WriteLine($"В = {b}");
                    }
                    else
                    {
                        Console.WriteLine("Ошибка: введите корректное число.");
                    }
                    break;
                case "3":
                    Console.WriteLine($"Результат: {a} + {b} = {a + b}");
                    break;
               case "4":
                    Console.WriteLine($"Результат: {a} - {b} = {a - b}");
                    break;
                case "5":
                    Console.WriteLine($"Результат: {a} * {b} = {a * b}");
                    break;
                case "6":
                    if (b == 0)
                    {
                        Console.WriteLine("Ошибка: деление на ноль невозможно.");
                    }
                    else
                    {
                        Console.WriteLine($"Результат: {a} / {b} = {a / b}");
                    }
                    break;
                case "0":
                    return;
                default:
                    Console.WriteLine("Неверный выбор.");
                    break;
            }
        }
    }
}