using System;

abstract class Root
{
    public virtual void Calculate() { }
    public virtual void Print() { }
}

class Linear : Root
{
    double a, b;
    double x;
    bool hasSolution = true;

    public Linear(double a, double b)
    {
        this.a = a;
        this.b = b;
    }

    public override void Calculate()
    {
        if (a == 0)
        {
            hasSolution = false;
            return;
        }
        x = -b / a;
    }

    public override void Print()
    {
        if (hasSolution)
            Console.WriteLine($"Linear root: x = {x}");
        else
            Console.WriteLine("Linear equation has no solution");
    }
}

class Square : Root
{
    double a, b, c;
    double x1, x2;
    double d;
    int rootsCount;

    public Square(double a, double b, double c)
    {
        this.a = a;
        this.b = b;
        this.c = c;
    }

    public override void Calculate()
    {
        if (a == 0)
        {
            rootsCount = -1;
            return;
        }

        d = b * b - 4 * a * c;

        if (d > 0)
        {
            x1 = (-b + Math.Sqrt(d)) / (2 * a);
            x2 = (-b - Math.Sqrt(d)) / (2 * a);
            rootsCount = 2;
        }
        else if (d == 0)
        {
            x1 = -b / (2 * a);
            rootsCount = 1;
        }
        else
        {
            rootsCount = 0;
        }
    }

    public override void Print()
    {
        switch (rootsCount)
        {
            case 2:
                Console.WriteLine($"Square roots: x1 = {x1}, x2 = {x2}");
                break;
            case 1:
                Console.WriteLine($"Square root: x = {x1}");
                break;
            case 0:
                Console.WriteLine("No real roots");
                break;
            case -1:
                Console.WriteLine("Not a quadratic equation");
                break;
        }
    }
}

class Program
{
    static void Main()
    {
        Root r1 = new Linear(2, 4);
        r1.Calculate();
        r1.Print();

        Root r2 = new Square(1, -3, 2);
        r2.Calculate();
        r2.Print();

        Console.ReadKey();
    }
}