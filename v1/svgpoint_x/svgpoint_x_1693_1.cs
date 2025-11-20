using System;
using Aspose.Svg;                 // SVG document classes
using Aspose.Svg.DataTypes;      // SVGPoint, SVGMatrix, etc.

class Program
{
    static void Main()
    {
        // Create a fresh SVGPoint (initially (0,0))
        SVGPoint pt = new SVGSVGElement().CreateSVGPoint();

        // Set the coordinates
        pt.X = 120.5f;   // <-- using SVGPoint.X
        pt.Y = 80.0f;    // using SVGPoint.Y just for completeness

        Console.WriteLine($"Original point: {pt}");

        // Optional: apply a simple translation matrix (dx = 30, dy = 15)
        SVGMatrix translate = new SVGMatrix();
        translate.E = 30;   // translation in X
        translate.F = 15;   // translation in Y

        SVGPoint transformed = pt.MatrixTransform(translate);
        Console.WriteLine($"After translation: {transformed}");
    }
}
