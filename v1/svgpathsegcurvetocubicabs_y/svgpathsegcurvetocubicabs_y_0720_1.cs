using System;
using Aspose.Svg;
using Aspose.Svg.Paths;

class Program
{
    static void Main()
    {
        // 1️⃣ Create an absolute cubic‑bezier segment.
        var cubic = new SVGPathSegCurvetoCubicAbs
        {
            // first control point (absolute)
            X1 = 20f,
            Y1 = 30f,

            // second control point (absolute)
            X2 = 80f,
            Y2 = 30f,

            // end point (absolute) – initial Y = 60
            X  = 100f,
            Y  = 60f
        };

        // 2️⃣ Read the current Y coordinate of the end point.
        Console.WriteLine($"Initial end‑point Y = {cubic.Y}");

        // 3️⃣ Change the Y coordinate – move the end point vertically.
        cubic.Y = 120f;
        Console.WriteLine($"Modified end‑point Y = {cubic.Y}");

        // 4️⃣ (Optional) Add the segment to a path‑segment list.
        var segList = new SVGPathSegList();
        segList.Add(cubic);

        // 5️⃣ (Optional) Create a simple SVG document that uses the segment.
        var doc  = new SVGDocument();
        var path = doc.CreateElement("path") as SVGPathElement;
        path.PathSegList = segList;               // assign the segment list
        doc.RootElement.AppendChild(path);
        doc.Save("CubicBezierExample.svg");
    }
}
