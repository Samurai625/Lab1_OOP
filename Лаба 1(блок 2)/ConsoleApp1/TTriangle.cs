using System;
namespace ConsoleApp1
{
    public class TTriangle : IEquatable<TTriangle>
    {
        private double[] sides = new double[3];

        public double A
        {
            get => sides[0];
            set { sides[0] = value; }
        }

        public double B
        {
            get => sides[1];
            set { sides[1] = value; }
        }

        public double C
        {
            get => sides[2];
            set { sides[2] = value; }
        }

        public double this[int index]
        {
            get
            {
                if (index < 0 || index > 2) throw new IndexOutOfRangeException("Індекс має бути 0, 1 або 2.");
                return sides[index];
            }
            set
            {
                if (index < 0 || index > 2) throw new IndexOutOfRangeException("Індекс має бути 0, 1 або 2.");
                sides[index] = value;
                ValidateSides();
            }
        }

        public TTriangle()
        {
            sides[0] = sides[1] = sides[2] = 1.0;
        }

        public TTriangle(double a, double b, double c)
        {
            sides[0] = a;
            sides[1] = b;
            sides[2] = c;
            ValidateSides();
        }

        public TTriangle(TTriangle other)
        {
            if (other == null) throw new ArgumentNullException(nameof(other));
            sides[0] = other.A;
            sides[1] = other.B;
            sides[2] = other.C;
        }

        protected void ValidateSides()
        {
            if (sides[0] <= 0 || sides[1] <= 0 || sides[2] <= 0)
                throw new ArgumentException("Довжини сторін мають бути додатні.");

            if (!(sides[0] + sides[1] > sides[2] &&
                  sides[0] + sides[2] > sides[1] &&
                  sides[1] + sides[2] > sides[0]))
            {
                throw new ArgumentException("Сума довжин будь-яких двох сторін має бути більшою за довжину третьої сторони.");
            }
        }

        public double Area()
        {
            double s = Perimeter() / 2.0;
            double area = s * (s - A) * (s - B) * (s - C);
            if (area < 0) throw new InvalidOperationException("Неможливо обчислити площу з заданими сторонами.");
            return Math.Sqrt(area);
        }

        public double Perimeter()
        {
            return A + B + C;
        }

        public virtual void Input()
        {
            Console.Write("Введіть довжину сторони A: ");
            A = ReadConsole();
            Console.Write("Введіть довжину сторони B: ");
            B = ReadConsole();
            Console.Write("Введіть довжину сторони C: ");
            C = ReadConsole();
            ValidateSides();
        }

        private double ReadConsole()
        {
            while (true)
            {
                if (double.TryParse(Console.ReadLine(), out double value) && value > 0)
                {
                    return value;
                }
                Console.Write("Невірне значення. Спробуйте ще раз: ");
            }
        }

        public virtual void Print()
        {
            Console.WriteLine(ToString());
        }

        public override string ToString()
        {
            return $"TTriangle: A = {A:F3}, B = {B:F3}, C = {C:F3} | Perimeter = {Perimeter():F3} | Area = {Area():F3}";
        }

        public static TTriangle operator *(TTriangle t, double k)
        {
            if (t == null) throw new ArgumentException(nameof(t));
            if (k <= 0) throw new ArgumentException("Коефіцієнт має бути додатнім.");
            return new TTriangle(t.A * k, t.B * k, t.C * k);
        }

        public static TTriangle operator *(double k, TTriangle t) => t * k;

        private const double EPS = 1e-9;

        public bool Equals(TTriangle other)
        {
            if (other == null) return false;

            double[] s1 = { A, B, C };
            double[] s2 = { other.A, other.B, other.C };
            Array.Sort(s1);
            Array.Sort(s2);
            for (int i = 0; i < 3; i++)
            {
                if (Math.Abs(s1[i] - s2[i]) > EPS) return false;
            }
            return true;
        }

        public override bool Equals(object obj) => Equals(obj as TTriangle);

        public override int GetHashCode()
        {
            double[] s = { A, B, C };
            Array.Sort(s);
            unchecked
            {
                int hash = 17;
                hash = hash * 23 + s[0].GetHashCode();
                hash = hash * 23 + s[1].GetHashCode();
                hash = hash * 23 + s[2].GetHashCode();
                return hash;
            }
        }

        public static bool operator ==(TTriangle t1, TTriangle t2)
        {
            if (ReferenceEquals(t1, t2)) return true;
            if (t1 is null || t2 is null) return false;
            return t1.Equals(t2);
        }

        public static bool operator !=(TTriangle t1, TTriangle t2) => !(t1 == t2);

        public void RandomSides()
        {
            Random rand = new Random();
            for (int i = sides.Length - 1; i > 0; i--)
            {
                int j = rand.Next(i + 1);
                double temp = sides[i];
                sides[i] = sides[j];
                sides[j] = temp;
            }
        }
    }
}