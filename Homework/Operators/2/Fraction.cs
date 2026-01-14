using System;
using System.Collections.Generic;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Homework.Operators._2
{
    public class Fraction
    {
        public int Numerator { get; set; }
        public int Denominator { get; set; }
        public Fraction(int numerator, int denominator)
        {
            if (denominator == 0)
                throw new ArgumentException("Denominator cannot be zero");

            if (denominator < 0)
            {
                numerator = -numerator;
                denominator = -denominator;
            }

            int g = GCD(Math.Abs(numerator), denominator);
            Numerator = numerator / g;
            Denominator = denominator / g;
        }
        public static int GCD(int a, int b)
        {
            while (b != 0)
            {
                int t = b;
                b = a % b;
                a = t;
            }
            return Math.Abs(a);
        }

        public static Fraction operator+ (Fraction a, Fraction b)
        {
            int g = GCD(a.Denominator, b.Denominator);

            int numerator =
                a.Numerator * (b.Denominator / g) +
                b.Numerator * (a.Denominator / g);

            int denominator =
                (a.Denominator / g) * b.Denominator;

            return new Fraction(numerator, denominator);
        }

        public static Fraction operator -(Fraction a, Fraction b)
        {
            int g = GCD(a.Denominator, b.Denominator);

            int numerator =
                a.Numerator * (b.Denominator / g) -
                b.Numerator * (a.Denominator / g);

            int denominator =
                (a.Denominator / g) * b.Denominator;

            return new Fraction(numerator, denominator);
        }

        public static Fraction operator *(Fraction a, Fraction b)
        {
            return new Fraction(a.Numerator*b.Numerator, a.Denominator*b.Denominator);
        }

        public static Fraction operator /(Fraction a, Fraction b)
        {
            if (b.Numerator == 0)
                throw new DivideByZeroException("Cannot divide by zero fraction");
            return new Fraction(a.Numerator * b.Denominator, a.Denominator * b.Numerator);
        }

        public static bool operator ==(Fraction a, Fraction b)
        {
            if (ReferenceEquals(a, b)) return true;
            if (a is null || b is null) return false;

            return a.Numerator == b.Numerator &&
                   a.Denominator == b.Denominator;
        }

        public static bool operator !=(Fraction a, Fraction b)
        {
            return !(a == b);
        }

        public double ToDouble()
        {
            return (double)Numerator / Denominator;
        }

        public override string ToString()
        {
            return $"{Numerator}/{Denominator}";
        }
    }
}
