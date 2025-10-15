using System;
using System.Formats.Asn1;
using System.Security.Cryptography.X509Certificates;

namespace ConsoleApp1
{
    public class TTrianglePrizm : TTriangle
    {
        private double height;

        public double Height
        {
            get => height;
            set
            {
                if (value <= 0) throw new ArgumentException("Висота повинна бути додатною.");
                height = value;
            }
        }

        public TTrianglePrizm() : base()
        {
            height = 1.0;
        }

        public TTrianglePrizm(double a, double b, double c, double height) : base(a, b, c)
        {
            Height = height;
        }

        public TTrianglePrizm(TTrianglePrizm other) : base(other)
        {
            if (other == null) throw new ArgumentNullException(nameof(other));
            Height = other.Height;
        }

        public double Volume()
        {
            return Area() * Height;
        }

        public override void Input()
        {
            Console.WriteLine("Введіть дані трикутника(призми):");
            base.Input();
            Console.Write("Введіть висоту: ");
            Height = ReadConsole();
        }

        private double ReadConsole()
        {
            while (true)
            {
                string input = Console.ReadLine();
                if (double.TryParse(input, out double value) && value > 0)
                    return value;
                Console.Write("Некоректне значення. Спробуйте ще раз: ");
            }
        }

        public override void Print()
        {
            Console.WriteLine(ToString());
        }
        
        public override string ToString()
        {
            return $"TTrianglePrizm: A={A:F3}, B={B:F3}, C={C:F3}, H={Height:F3} | Area={Area():F3}| Volume={Volume():F3}";
        }
    }
}