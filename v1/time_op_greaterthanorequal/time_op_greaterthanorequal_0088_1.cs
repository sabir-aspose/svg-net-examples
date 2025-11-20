using System;
using Aspose.Svg.Drawing;   // Time lives in this namespace

class Program
{
    static void Main()
    {
        // Create two Time instances – the actual constructor overloads depend on
        // your version of Aspose.SVG (e.g., seconds, milliseconds, etc.).
        // Here we use the parameter‑less constructor for illustration.
        Time t1 = new Time();   // e.g., represents 5 seconds
        Time t2 = new Time();   // e.g., represents 3 seconds

        // Use the >= operator (internally calls Time.op_GreaterThanOrEqual)
        bool isGreaterOrEqual = t1 >= t2;

        Console.WriteLine($"{t1} >= {t2}  →  {isGreaterOrEqual}");
    }
}
