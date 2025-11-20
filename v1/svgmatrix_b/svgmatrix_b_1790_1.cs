using System;
using Aspose.Svg;               // Core namespace
using Aspose.Svg.DataTypes;    // SVGMatrix lives here

class Program
{
    static void Main()
    {
        // 1. Create a fresh identity matrix (a = d = 1, the rest = 0)
        SVGMatrix matrix = new SVGMatrix();

        // 2. Inspect the default B value (should be 0)
        Console.WriteLine($"Default B = {matrix.B}");

        // 3. Change B – this adds a vertical‑shear of 0.5
        matrix.B = 0.5f;

        // 4. Apply an additional translation (just to show chaining)
        SVGMatrix transformed = matrix.Translate(30f, 20f);

        // 5. Output the full matrix components
        Console.WriteLine("After setting B and translating:");
        Console.WriteLine($"A = {transformed.A}, B = {transformed.B}, C = {transformed.C}");
        Console.WriteLine($"D = {transformed.D}, E = {transformed.E}, F = {transformed.F}");

        // 6. Or simply use ToString()
        Console.WriteLine("Matrix as string: " + transformed.ToString());
    }
}
