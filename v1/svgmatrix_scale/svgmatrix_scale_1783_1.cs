using System;
using Aspose.Svg;
using Aspose.Svg.DataTypes;   // SVGMatrix lives here

class Program
{
    static void Main()
    {
        // 1. Start with the identity matrix (a=1, d=1, others = 0)
        SVGMatrix identity = new SVGMatrix
        {
            A = 1, B = 0,
            C = 0, D = 1,
            E = 0, F = 0
        };

        // 2. Apply a uniform scale of 2.5 (both X and Y are multiplied by 2.5)
        SVGMatrix scaled = identity.Scale(2.5f);

        // 3. Show the resulting matrix components
        Console.WriteLine("Scaled matrix:");
        Console.WriteLine($"A = {scaled.A}, B = {scaled.B}");
        Console.WriteLine($"C = {scaled.C}, D = {scaled.D}");
        Console.WriteLine($"E = {scaled.E}, F = {scaled.F}");

        // 4. (Optional) chain another transformation – e.g., translate by (30, 10)
        SVGMatrix final = scaled.Translate(30f, 10f);
        Console.WriteLine("\nAfter translation:");
        Console.WriteLine($"A = {final.A}, B = {final.B}");
        Console.WriteLine($"C = {final.C}, D = {final.D}");
        Console.WriteLine($"E = {final.E}, F = {final.F}");
    }
}
