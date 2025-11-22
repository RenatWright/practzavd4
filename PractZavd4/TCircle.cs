using System;

class TCircle
{
    private double radius;

    public TCircle()
    {
        radius = 0;
    }

    public TCircle(double radius)
    {
        this.radius = radius;
    }

    public TCircle(TCircle other)
    {
        this.radius = other.radius;
    }

    public double Radius
    {
        get => radius;
        set => radius = value >= 0 ? value : 0;
    }

    public void Input()
    {
        Console.Write("Введіть радіус: ");
        Radius = double.Parse(Console.ReadLine());
    }

    public void Output()
    {
        Console.WriteLine($"Радіус: {radius}");
    }

    public double Area()
    {
        return Math.PI * radius * radius;
    }

    public double Length()
    {
        return 2 * Math.PI * radius;
    }

    public int CompareTo(TCircle other)
    {
        if (this.radius > other.radius) return 1;
        if (this.radius < other.radius) return -1;
        return 0;
    }

    public static TCircle operator +(TCircle a, TCircle b)
        => new TCircle(a.radius + b.radius);

    public static TCircle operator -(TCircle a, TCircle b)
        => new TCircle(Math.Max(0, a.radius - b.radius));

    public static TCircle operator *(TCircle a, double k)
        => new TCircle(a.radius * k);

    public static TCircle operator *(double k, TCircle a)
        => new TCircle(a.radius * k);
}
