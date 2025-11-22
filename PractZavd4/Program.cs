using System;

class Program
{
    static void Main()
    {
        TCircle c1 = new TCircle();
        c1.Input();

        TCircle c2 = new TCircle(5);

        Console.WriteLine("\n--- Дані кола 1 ---");
        c1.Output();
        Console.WriteLine($"Площа: {c1.Area()}");
        Console.WriteLine($"Довжина: {c1.Length()}");

        Console.WriteLine("\n--- Дані кола 2 ---");
        c2.Output();

        Console.WriteLine("\nПорівняння c1 з c2: " + c1.CompareTo(c2));

        TCircle sum = c1 + c2;
        Console.WriteLine($"\nДодавання радіусів: {sum.Radius}");

        TCircle diff = c1 - c2;
        Console.WriteLine($"Віднімання радіусів: {diff.Radius}");

        TCircle scaled = c1 * 3;
        Console.WriteLine($"Множення радіуса c1 на 3: {scaled.Radius}");
    }
}
