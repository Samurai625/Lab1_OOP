using System;
namespace ConsoleApp1
{
    class Program
    {
        static void Main()
        {
            Rectangle rect = Rectangle.Input();

            rect.Print();

            Console.WriteLine("\nДо використання індексатора:");
            Console.WriteLine($"rect[0] = {rect[0]}");
            Console.WriteLine($"rect[1] = {rect[1]}");

            rect[0] = 15;
            rect[1] = 5;

            Console.WriteLine("\nПісля змін сторін через індексатор:");
            rect.Print();
        }
    }
}