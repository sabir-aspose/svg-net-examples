using System;
using Aspose.Svg.Drawing;      // Angle lives in this namespace

class Program
{
    static void Main()
    {
        // Create two Angle objects (the actual constructors / factory methods
        // depend on your version of Aspose.SVG – here we use the default ctor
        // just for illustration).
        Angle angleA = new Angle();   // e.g. 45°
        Angle angleB = new Angle();   // e.g. 45°
        Angle angleC = new Angle();   // e.g. 90°

        // Equality test – uses Angle.op_Equality behind the scenes
        bool aEqualsB = angleA == angleB;
        bool aEqualsC = angleA == angleC;

        Console.WriteLine($"angleA == angleB : {aEqualsB}");
        Console.WriteLine($"angleA == angleC : {aEqualsC}");
    }
}
