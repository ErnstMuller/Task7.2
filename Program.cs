using System;


class Program
{
    static void Main()
    {
        Console.WriteLine("\nТестирование принадлежности точки области:");
        Console.WriteLine($"Точка (0.5, 1.0): {IsInArea22(0.5, 1.0)}");
        Console.WriteLine($"Точка (1.5, 0.5): {IsInArea22(1.5, 0.5)}");
        Console.WriteLine($"Точка (2.5, 1.5): {IsInArea22(2.5, 1.5)}");
    }

    static bool IsInArea22(double x, double y)
    {
        return x >= 0 && x <= 2 && y >= 0.5 && y <= 1.5;
    }
}