using System;
using ConsoleApp1;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Тест TTriangle ===");
        try
        {
            var t1 = new TTriangle();
            Console.WriteLine("Введіть дані трикутника t1");
            t1.Input();
            t1.Print();

            var t2 = new TTriangle();
            Console.WriteLine("Введіть дані трикутника t2");
            t2.Input();
            t2.Print();

            Console.WriteLine("\nМножимо t1 на 2:");
            var t3 = t1 * 2.0;
            t3.Print();

            Console.WriteLine("\nМножимо 0.5 * t1:");
            var t4 = 0.5 * t1;
            t4.Print();

            Console.WriteLine($"\nЧи t1 == t3? { (t1 == t3 ? "так":"ні") }");

            var t5 = new TTriangle();
            t5.Input();
            t5.Print();
            Console.WriteLine($"t1 == t5? { (t1 == t5 ? "так":"ні") }");

            // Індексатор
            Console.WriteLine("\nДоступ через індексатор для t1:");
            Console.WriteLine($"A через [0] = {t1[0]}, B через [1] = {t1[1]}, C через [2] = {t1[2]}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Помилка: {ex.Message}");
        }

        Console.WriteLine("\n=== Тест TTrianglePrizm ===");
        try
        {
            var prism = new TTrianglePrizm();
            Console.WriteLine("Введіть дані призми:");
            prism.Input();
            prism.Print();
            Console.WriteLine($"Об'єм призми: {prism.Volume():F3}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Помилка: {ex.Message}");
        }

        Console.WriteLine("\nКінець. Натисніть Enter для виходу.");
        Console.ReadLine();
    }
}
