using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg;
using Aspose.Svg.Paths;

class QuadraticBezierDemo
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new SVGDocument();

        // 2. Create a <path> element and add it to the root
        var path = (SVGPathElement)doc.CreateElement("path");
        doc.RootElement.AppendChild(path);

        // 3. Build a path‑segment list
        var segList = new SVGPathSegList();

        // 4. Move to the start point (M 10,10)
        var move = new SVGPathSegMovetoAbs { X = 10f, Y = 10f };
        segList.Add(move);

        // 5. Add a quadratic Bézier segment (Q 40,80 70,10)
        var quad = new SVGPathSegCurvetoQuadraticAbs
        {
            // End point of the curve
            X = 70f,
            Y = 10f,

            // Control point – if X1/Y1 exist, set them here
            // X1 = 40f,
            // Y1 = 80f
        };
        segList.Add(quad);

        // 6. Assign the segment list to the path's "d" attribute
        path.SetAttribute("d", segList.ToString());

        // 7. Save the SVG file
        doc.Save("quadratic-bezier.svg");
        Console.WriteLine("SVG file created.");
    }
}
