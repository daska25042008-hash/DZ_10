using System;
namespace BankLibrary
{
    public class Complex
    {
        private double real;
        private double imaginary;
        public Complex(double r, double i)
        {
            real = r;
            imaginary = i;
        }
        public static Complex operator +(Complex a, Complex b)
        {
            return new Complex(
                a.real + b.real,
                a.imaginary + b.imaginary);
        }
        public static Complex operator -(Complex a, Complex b)
        {
            return new Complex(
                a.real - b.real,
                a.imaginary - b.imaginary);
        }
        public static Complex operator *(Complex a, Complex b)
        {
            return new Complex(
                a.real * b.real - a.imaginary * b.imaginary,
                a.real * b.imaginary + a.imaginary * b.real);
        }
        public static bool operator ==(Complex a, Complex b)
        {
            if (ReferenceEquals(a, b))
                return true;
            if (ReferenceEquals(a, null) || ReferenceEquals(b, null))
                return false;
            return a.real == b.real && a.imaginary == b.imaginary;
        }
        public static bool operator !=(Complex a, Complex b)
        {
            return !(a == b);
        }
        public override bool Equals(object? obj)
        {
            if (obj is Complex number)
                return this == number;
            return false;
        }
        public override int GetHashCode()
        {
            return HashCode.Combine(real, imaginary);
        }
        public override string ToString()
        {
            if (imaginary < 0)
                return real + " - " + Math.Abs(imaginary) + "i";
            return real + " + " + imaginary + "i";
        }
    }
}
