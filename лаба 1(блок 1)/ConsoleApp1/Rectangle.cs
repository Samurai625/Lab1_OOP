using System;
namespace ConsoleApp1
{
    public class Rectangle
    {
        private double a;
        private double b;

        public Rectangle(double a, double b)
        {
            this.a = a;
            this.b = b;
        }

        public double this[int index]
        {
            get
            {
                if (index == 0) return a;
                else if (index == 1) return b;
                else throw new IndexOutOfRangeException("Індекс може були лише 0 або 1.");
            }
            set
            {
                if (index == 0) a = value;
                else if (index == 1) b = value;
                else throw new IndexOutOfRangeException("Індекс може були лише 0 або 1.");
            }
        }

        public double Area()
        {
            return a * b;
        }

        public double Perimeter()
        {
            return 2 * (a + b);
        }

        public void Print()
        {
            Console.WriteLine($"Прямокутник: сторона a = {a}, сторона b = {b}");
            Console.WriteLine($"Площа: {Area()}");
            Console.WriteLine($"Периметр: {Perimeter()}");
        }

        public static Rectangle Input()
        {
            Console.Write("Введіть сторону a: ");
            double a = double.Parse(Console.ReadLine()!);
            Console.Write("Введіть сторону b: ");
            double b = double.Parse(Console.ReadLine()!);
            if( a <= 0 || b <= 0)
                throw new ArgumentException("Сторони повинні бути додатними числами.");
            return new Rectangle(a, b);
        }
    }
}