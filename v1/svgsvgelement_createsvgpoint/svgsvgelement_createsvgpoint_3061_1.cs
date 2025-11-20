using System;
using Aspose.Svg;                 // SVG DOM classes
using Aspose.Svg.DataTypes;      // SVGPoint, SVGPointList, etc.

class Program
{
    static void Main()
    {
        // Load an SVG file (any valid SVG – the file itself is not required for the point)
        var document = new SVGDocument("sample.svg");

        // Get the root <svg> element – it is an SVGSVGElement
        SVGSVGElement root = document.RootElement as SVGSVGElement;

        // 1️⃣ Create a fresh SVGPoint (initially 0,0)
        SVGPoint pt = root.CreateSVGPoint();

        // 2️⃣ Assign the coordinates you need
        pt.X = 150.5f;
        pt.Y = 75.0f;

        // 3️⃣ Use the point – here we just print it
        Console.WriteLine($"Created point: {pt}");   // calls SVGPoint.ToString()
        // Output: Created point: (150.5, 75)

        // (Optional) Add the point to a list if you need a collection
        SVGPointList list = new SVGPointList();
        list.AppendItem(pt);
        Console.WriteLine($"List contains {list.Length} point(s): {list[0]}");
    }
}
