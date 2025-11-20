using System;
using Aspose.Svg;                 // Root namespace
using Aspose.Svg.DataTypes;      // SVGPoint lives here

class Program
{
    static void Main()
    {
        // 1. Create a fresh SVGPoint (initially (0,0)).
        SVGPoint pt = new SVGSVGElement().CreateSVGPoint();

        // 2. Set the coordinates.
        pt.X = 120.5f;   // X‑coordinate
        pt.Y = 80.0f;    // Y‑coordinate – the property we are demonstrating

        // 3. Use the Y value – here we just print it.
        Console.WriteLine($"Point = ({pt.X}, {pt.Y})");

        // 4. Modify Y again to show that the setter works.
        pt.Y += 15.0f;
        Console.WriteLine($"After moving down, Y = {pt.Y}");
    }
}
