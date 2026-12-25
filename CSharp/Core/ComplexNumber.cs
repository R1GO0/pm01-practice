namespace Core;

public sealed class ComplexNumber
{
    public double Real { get; }
    public double Imaginary { get; }

    public ComplexNumber(double real, double imaginary)
    {
        if (!double.IsFinite(real) || !double.IsFinite(imaginary))
            throw new ArgumentException("Число вне допустимого диапазона.");
        Real = real;
        Imaginary = imaginary;
    }

    public override string ToString()
    {
        string sign = Imaginary < 0 ? "-" : "+";
        return $"{Real} {sign} {Math.Abs(Imaginary)}i";
    }

    public ComplexNumber Conjugate() => new ComplexNumber(Real, -Imaginary);

    public ComplexNumber Multiply(double k) => new ComplexNumber(Real * k, Imaginary * k);

    public ComplexNumber Multiply(ComplexNumber z)
    {
        return new ComplexNumber(Real * z.Real - Imaginary * z.Imaginary,
                                 Real * z.Imaginary + Imaginary * z.Real);
    }

    public static bool operator ==(ComplexNumber a, ComplexNumber b)
    {
        if (ReferenceEquals(a, b)) return true;
        if (a is null || b is null) return false;
        return a.Real == b.Real && a.Imaginary == b.Imaginary;
    }

    public static bool operator !=(ComplexNumber a, ComplexNumber b) => !(a == b);
    public override bool Equals(object obj) => obj is ComplexNumber z && this == z;
    public override int GetHashCode() => HashCode.Combine(Real, Imaginary);
}
