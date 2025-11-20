using System;
using Aspose.Svg.Drawing;   // Time lives in this namespace

class Program
{
    static void Main()
    {
        // Create two Time values – the exact constructor depends on the version you use.
        // Here we assume a constructor that takes a numeric value and a UnitType.
        Time t1 = new Time(2.0, UnitType.Second);   // 2 seconds
        Time t2 = new Time(5.0, UnitType.Second);   // 5 seconds

        // Use the <= operator (internally calls Time.op_LessThanOrEqual)
        bool isLessOrEqual = t1 <= t2;

        Console.WriteLine($"{t1} <= {t2}  →  {isLessOrEqual}");
        // Expected output: "2s <= 5s  →  True"
    }
}
