namespace RationalNumberTask
{
    class RationalNumber
    {
        private int numerator;
        private int denominator;

        public RationalNumber(int numerator, int denominator)
        {
            if (denominator == 0)
            {
                throw new ArgumentException("Знаменатель не может быть равен нулю.");
            }
            if (denominator < 0)
            {
                this.numerator = -numerator;
                this.denominator = -denominator;
            }
            else
            {
                this.numerator = numerator;
                this.denominator = denominator;
            }
        }
        // 1. Переопределение базовых методов
        public override string ToString()
        {
            return $"{numerator}/{denominator}";
        }
        public override bool Equals(object obj)
        {
            if (obj is RationalNumber other)
            {
                return (long)numerator * other.denominator == (long)other.numerator * denominator;
            }
            return false;
        }

        public override int GetHashCode()
        {
            return ((double)numerator / denominator).GetHashCode();
        }
        //Операторы сравнения (==, !=, <, >, <=, >=)
        public static bool operator ==(RationalNumber r1, RationalNumber r2)
        {
            if (ReferenceEquals(r1, null) && ReferenceEquals(r2, null)) return true;
            if (ReferenceEquals(r1, null) || ReferenceEquals(r2, null)) return false;
            return r1.Equals(r2);
        }
        public static bool operator !=(RationalNumber r1, RationalNumber r2)
        {
            return !(r1 == r2);
        }
        public static bool operator >(RationalNumber r1, RationalNumber r2)
        {
            return (long)r1.numerator * r2.denominator > (long)r2.numerator * r1.denominator;
        }
        public static bool operator <(RationalNumber r1, RationalNumber r2)
        {
            return (long)r1.numerator * r2.denominator < (long)r2.numerator * r1.denominator;
        }
        public static bool operator >=(RationalNumber r1, RationalNumber r2)
        {
            return (long)r1.numerator * r2.denominator >= (long)r2.numerator * r1.denominator;
        }
        public static bool operator <=(RationalNumber r1, RationalNumber r2)
        {
            return (long)r1.numerator * r2.denominator <= (long)r2.numerator * r1.denominator;
        }
        // Арифметические операторы
        public static RationalNumber operator +(RationalNumber r1, RationalNumber r2)
        {
            int newNumerator = (r1.numerator * r2.denominator) + (r2.numerator * r1.denominator);
            int newDenominator = r1.denominator * r2.denominator;
            return new RationalNumber(newNumerator, newDenominator);
        }
        public static RationalNumber operator -(RationalNumber r1, RationalNumber r2)
        {
            int newNumerator = (r1.numerator * r2.denominator) - (r2.numerator * r1.denominator);
            int newDenominator = r1.denominator * r2.denominator;
            return new RationalNumber(newNumerator, newDenominator);
        }
        public static RationalNumber operator *(RationalNumber r1, RationalNumber r2)
        {
            return new RationalNumber(r1.numerator * r2.numerator, r1.denominator * r2.denominator);
        }
        public static RationalNumber operator /(RationalNumber r1, RationalNumber r2)
        {
            if (r2.numerator == 0) throw new DivideByZeroException();
            return new RationalNumber(r1.numerator * r2.denominator, r1.denominator * r2.numerator);
        }
        public static RationalNumber operator %(RationalNumber r1, RationalNumber r2)
        {
            RationalNumber divResult = r1 / r2;
            int integerPart = (int)divResult;
            RationalNumber integerPartRational = integerPart;
            return r1 - (r2 * integerPartRational);
        }
        // Унарные операции
        public static RationalNumber operator ++(RationalNumber r)
        {
            return new RationalNumber(r.numerator + r.denominator, r.denominator);
        }
        public static RationalNumber operator --(RationalNumber r)
        {
            return new RationalNumber(r.numerator - r.denominator, r.denominator);
        }
        // Преобразования типов
        public static implicit operator RationalNumber(int x)
        {
            return new RationalNumber(x, 1);
        }
        public static explicit operator float(RationalNumber r)
        {
            return (float)r.numerator / r.denominator;
        }
        public static explicit operator int(RationalNumber r)
        {
            return r.numerator / r.denominator;
        }
    }

}
