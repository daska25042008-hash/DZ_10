using DZ_10.Classes;
namespace DZ_10
{
    class Program
    {
        static void Main(string[] args)
        {
            Rational a = new Rational(1, 2);
            Rational b = new Rational(3, 4);
            Rational c = new Rational(2, 4);
            Console.WriteLine("Исходные дроби:");
            Console.WriteLine("a = " + a);
            Console.WriteLine("b = " + b);
            Console.WriteLine("c = " + c);
            Console.WriteLine();
            Console.WriteLine("Операторы сравнения:");
            Console.WriteLine("a == c: " + (a == c));
            Console.WriteLine("a != b: " + (a != b));
            Console.WriteLine("a.Equals(c): " + a.Equals(c));
            Console.WriteLine("a < b: " + (a < b));
            Console.WriteLine("a > b: " + (a > b));
            Console.WriteLine("a <= c: " + (a <= c));
            Console.WriteLine("a >= c: " + (a >= c));
            Console.WriteLine();
            Console.WriteLine("Арифметические операторы:");
            Console.WriteLine("a + b = " + (a + b));
            Console.WriteLine("a - b = " + (a - b));
            Console.WriteLine("a * b = " + (a * b));
            Console.WriteLine("a / b = " + (a / b));
            Console.WriteLine("a % b = " + (a % b));
            Console.WriteLine();
            Console.WriteLine("Инкремент и декремент:");
            Rational d = new Rational(1, 2);
            Console.WriteLine("Начальное значение d: " + d);
            d++;
            Console.WriteLine("После d++: " + d);
            d--;
            Console.WriteLine("После d--: " + d);
            Console.WriteLine();
            Console.WriteLine("Преобразование типов:");
            Rational fromInt = 5;
            Rational fromFloat = (Rational)1.25f;
            float toFloat = a;
            int toInt = (int)b;
            Console.WriteLine("Из int в Rational: " + fromInt);
            Console.WriteLine("Из float в Rational: " + fromFloat);
            Console.WriteLine("Из Rational в float: " + toFloat);
            Console.WriteLine("Из Rational в int: " + toInt);
        }
    }
}
