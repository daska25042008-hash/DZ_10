using BankLibrary;
namespace DZ_10
{
    class Program
    {
        static void Main(string[] args)
        {
            Complex a = new Complex(3, 2);
            Complex b = new Complex(1, 4);
            Console.WriteLine("Первое число: " + a);
            Console.WriteLine("Второе число: " + b);
            Console.WriteLine();
            Console.WriteLine("Сложение: " + (a + b));
            Console.WriteLine("Вычитание: " + (a - b));
            Console.WriteLine("Умножение: " + (a * b));
            Console.WriteLine();
            Console.WriteLine("Проверка равенства:");
            Console.WriteLine("a == b: " + (a == b));
            Console.WriteLine("a != b: " + (a != b));
            Complex c = new Complex(3, 2);
            Console.WriteLine("a == c: " + (a == c));
        }
    }
}
