using System;
using Aspose.Svg.Drawing;   // Angle lives in this namespace

class Program
{
    static void Main()
    {
        // Create two Angle objects.
        // (The exact constructor depends on the version of Aspose.SVG you use;
        //  for example you can use `new Angle(30, AngleUnit.Degree)` or a factory method.)
        Angle angleA = new Angle(/* value */ 30, /* unit */ AngleUnit.Degree);
        Angle angleB = new Angle(/* value */ 45, /* unit */ AngleUnit.Degree);

        // Use the overloaded != operator (Angle.op_Inequality)
        bool areDifferent = angleA != angleB;

        Console.WriteLine($"angleA ({angleA}) != angleB ({angleB})  →  {areDifferent}");
        // Output: angleA (30°) != angleB (45°)  →  True
    }
}
