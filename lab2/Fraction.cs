using System;

namespace Lab2
{
    // Дробь: числитель и знаменатель. Операции возвращают новую дробь.
    public class Fraction
    {
        private int numerator;
        private int denominator;

        public int Numerator
        {
            get { return numerator; }
            private set { numerator = value; }
        }

        public int Denominator
        {
            get { return denominator; }
            private set { denominator = value; }
        }

        public Fraction() : this(0, 1)
        {
        }

        public Fraction(int numerator, int denominator)
        {
            if (denominator == 0)
            {
                throw new ArgumentException("Знаменатель не может быть нулём.", nameof(denominator));
            }
            this.numerator = numerator;
            this.denominator = denominator;
        }

        public override string ToString()
        {
            return numerator + "/" + denominator;
        }

        public Fraction Add(Fraction other)
        {
            int num = numerator * other.Denominator + other.Numerator * denominator;
            int den = denominator * other.Denominator;
            return new Fraction(num, den);
        }

        public Fraction Sub(Fraction other)
        {
            int num = numerator * other.Denominator - other.Numerator * denominator;
            int den = denominator * other.Denominator;
            return new Fraction(num, den);
        }

        public Fraction Mul(Fraction other)
        {
            return new Fraction(numerator * other.Numerator, denominator * other.Denominator);
        }

        public Fraction Div(Fraction other)
        {
            if (other.Numerator == 0)
            {
                throw new DivideByZeroException("Деление на нулевую дробь.");
            }
            return new Fraction(numerator * other.Denominator, denominator * other.Numerator);
        }

        public Fraction Add(int value)
        {
            return new Fraction(numerator + value * denominator, denominator);
        }

        public Fraction Sub(int value)
        {
            return new Fraction(numerator - value * denominator, denominator);
        }

        public Fraction Mul(int value)
        {
            return new Fraction(numerator * value, denominator);
        }

        public Fraction Div(int value)
        {
            if (value == 0)
            {
                throw new DivideByZeroException("Деление на ноль.");
            }
            return new Fraction(numerator, denominator * value);
        }
    }
}