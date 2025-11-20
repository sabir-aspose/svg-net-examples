using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create a PathBuilder and start a new sub‑path at (10,10)
        var pb = new PathBuilder()
                     .M(10, 10);               // absolute MoveTo

        // 2. Draw a straight line to (50,10)
        pb.Lr(40, 0);                       // relative LineTo (40,0)

        // 3. Add a relative quadratic‑bezier curve:
        //    control point offset (0,30), end point offset (40,0)
        pb.Qr(0, 30, 40, 0);

        // 4. Close the shape
        pb.Z();

        // 5. Build the SVG path data string
        string d = pb.Build();   // d = "M10 10 l40 0 q0 30 40 0 z"

        // 6. Create an SVG document and add the path
        var doc = new SvgDocument();
        var path = new SvgPath { D = d, Fill = "lightblue", Stroke = "black", StrokeWidth = 2 };
        doc.Root.AppendChild(path);

        // 7. Save the SVG (optional)
        doc.Save("QuadraticBezier.svg");
        Console.WriteLine("SVG created with path data: " + d);
    }
}
