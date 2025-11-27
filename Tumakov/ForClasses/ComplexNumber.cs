class ComplexNumber
{
    private double real;
    private double imaginary;
    public ComplexNumber(double real, double imaginary)
    {
        this.real = real;
        this.imaginary = imaginary;
    }
    public override string ToString()
    {
        if (imaginary >= 0) return $"{real} + {imaginary}i";
        return $"{real} - {-imaginary}i";
    }
    public override bool Equals(object obj)
    {
        if (obj is ComplexNumber other) return this.real == other.real && this.imaginary == other.imaginary;
        return false;
    }
    public override int GetHashCode()
    {
        return HashCode.Combine(real, imaginary);
    }
    public static bool operator ==(ComplexNumber c1, ComplexNumber c2)
    {
        if (ReferenceEquals(c1, null) && ReferenceEquals(c2, null)) return true;
        if (ReferenceEquals(c1, null) || ReferenceEquals(c2, null)) return false;
        return c1.Equals(c2);
    }
    public static bool operator !=(ComplexNumber c1, ComplexNumber c2)
    {
        return !(c1 == c2);
    }
    public static ComplexNumber operator +(ComplexNumber c1, ComplexNumber c2)
    {
        return new ComplexNumber(c1.real + c2.real, c1.imaginary + c2.imaginary);
    }
    public static ComplexNumber operator -(ComplexNumber c1, ComplexNumber c2)
    {
        return new ComplexNumber(c1.real - c2.real, c1.imaginary - c2.imaginary);
    }
    public static ComplexNumber operator *(ComplexNumber c1, ComplexNumber c2)
    {
        return new ComplexNumber((c1.real * c2.real) - (c1.imaginary * c2.imaginary), (c1.real * c2.imaginary) + (c1.imaginary * c2.real));
    }
}