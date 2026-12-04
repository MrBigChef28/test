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
                    Console.WriteLine("Пункт \"ввести А\" пока в разработке.");
                    break;
                case "2":
                    Console.WriteLine("Пункт \"ввести В\" пока в разработке.");
                    break;
                case "3":
                    Console.WriteLine("Операция \"+\" пока в разработке.");
                    break;
                case "4":
                    Console.WriteLine("Операция \"-\" пока в разработке.");
                    break;
                case "5":
                    Console.WriteLine("Операция \"*\" пока в разработке.");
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