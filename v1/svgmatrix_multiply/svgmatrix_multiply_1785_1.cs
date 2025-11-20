using System;
using Aspose.Svg;                 // Core namespace
using Aspose.Svg.DataTypes;      // SVGMatrix lives here

class Program
{
    static void Main()
    {
        // 1️⃣ Create a matrix that scales everything by 2
        SVGMatrix scale = new SVGMatrix();
        scale = scale.Scale(2.0f);               // [2 0 0] [0 2 0] [0 0 1]

        // 2️⃣ Create a matrix that translates by (30, 15)
        SVGMatrix translate = new SVGMatrix();
        translate = translate.Translate(30f, 15f); // [1 0 30] [0 1 15] [0 0 1]

        // 3️⃣ Combine the two transforms – first scale, then translate
        SVGMatrix combined = scale.Multiply(translate);

        // 4️⃣ Show the resulting components
        Console.WriteLine("Combined matrix:");
        Console.WriteLine($"A = {combined.A}");
        Console.WriteLine($"B = {combined.B}");
        Console.WriteLine($"C = {combined.C}");
        Console.WriteLine($"D = {combined.D}");
        Console.WriteLine($"E = {combined.E}");
        Console.WriteLine($"F = {combined.F}");
    }
}
