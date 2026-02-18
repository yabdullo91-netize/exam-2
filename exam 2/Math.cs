using System.Reflection.Emit;
using System;

namespace exam_2;

public class Mat
{
    public const double PI = 3.14;
    public const double E = 2.71;
    public double Abs(double value)
    {
        return Math.Abs(value);
    }
    public float Abs(float value)
    {
        return Math.Abs(value);
    }
    public int Abs(int value)
    {
        return Math.Abs(value);
    }
    public double Pow(double x, double y)
    {
        return Math.Pow(x,y);
    }
    public double Sqrt(int d)
    {
        return Math.Sqrt(d);
    }
    public int Max(int val1, int val2)
    {
        return Math.Max(val1,val2);
    }
    public int Min(int val1, int val2)
    {
        return Math.Min(val1,val2);
    }
}
