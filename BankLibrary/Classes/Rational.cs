using System;
namespace DZ_10.Classes
{
    public class Rational
    {
        private int numerator;
        private int denominator;
        public Rational(int n, int d)
        {
            if (d == 0)
                throw new ArgumentException("Знаменатель не может быть равен нулю");
            if (d < 0)
            {
                n = -n;
                d = -d;
            }
            int gcd = GCD(Math.Abs(n), d);
            numerator = n / gcd;
            denominator = d / gcd;
        }
        private static int GCD(int a, int b)
        {
            while (b != 0)
            {
                int temp = b;
                b = a % b;
                a = temp;
            }
            return a;
        }
        public static bool operator ==(Rational a, Rational b)
        {
            if (ReferenceEquals(a, b))
                return true;
            if (ReferenceEquals(a, null) || ReferenceEquals(b, null))
                return false;
            return (long)a.numerator * b.denominator ==
                   (long)b.numerator * a.denominator;
        }
        public static bool operator !=(Rational a, Rational b)
        {
            return !(a == b);
        }
        public override bool Equals(object? obj)
        {
            if (obj is Rational rational)
                return this == rational;
            return false;
        }
        public override int GetHashCode()
        {
            return HashCode.Combine(numerator, denominator);
        }
        public static bool operator <(Rational a, Rational b)
        {
            return (long)a.numerator * b.denominator <
                   (long)b.numerator * a.denominator;
        }
        public static bool operator >(Rational a, Rational b)
        {
            return b < a;
        }
        public static bool operator <=(Rational a, Rational b)
        {
            return !(a > b);
        }
        public static bool operator >=(Rational a, Rational b)
        {
            return !(a < b);
        }
        public static Rational operator +(Rational a, Rational b)
        {
            return new Rational(
                a.numerator * b.denominator + b.numerator * a.denominator,
                a.denominator * b.denominator);
        }
        public static Rational operator -(Rational a, Rational b)
        {
            return new Rational(
                a.numerator * b.denominator - b.numerator * a.denominator,
                a.denominator * b.denominator);
        }
        public static Rational operator *(Rational a, Rational b)
        {
            return new Rational(
                a.numerator * b.numerator,
                a.denominator * b.denominator);
        }
        public static Rational operator /(Rational a, Rational b)
        {
            if (b.numerator == 0)
                throw new DivideByZeroException("Деление на ноль");
            return new Rational(
                a.numerator * b.denominator,
                a.denominator * b.numerator);
        }
        public static Rational operator %(Rational a, Rational b)
        {
            if (b.numerator == 0)
                throw new DivideByZeroException("Деление на ноль");
            Rational result = a / b;
            int wholePart = result.numerator / result.denominator;
            return a - new Rational(wholePart, 1) * b;
        }
        public static Rational operator ++(Rational a)
        {
            return a + new Rational(1, 1);
        }
        public static Rational operator --(Rational a)
        {
            return a - new Rational(1, 1);
        }
        public static implicit operator Rational(int number)
        {
            return new Rational(number, 1);
        }
        public static explicit operator Rational(float number)
        {
            int denominator = 1000000;
            int numerator = (int)Math.Round(number * denominator);
            return new Rational(numerator, denominator);
        }
        public static implicit operator float(Rational number)
        {
            return (float)number.numerator / number.denominator;
        }
        public static explicit operator int(Rational number)
        {
            return number.numerator / number.denominator;
        }
        public override string ToString()
        {
            return numerator + "/" + denominator;
        }
    }
}
