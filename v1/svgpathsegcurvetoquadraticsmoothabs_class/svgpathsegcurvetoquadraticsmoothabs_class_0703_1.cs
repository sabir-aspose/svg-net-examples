using System;
using Aspose.Svg;
using Aspose.Svg.Paths;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new SVGDocument();

        // 2. Add a <path> element to the document
        var path = doc.CreateElement("path") as SVGPathElement;
        doc.RootElement.AppendChild(path);

        // 3. Build the path segment list
        var segList = new SVGPathSegList();

        //   a) Move to the start point (M 50 150)
        segList.Add(new SVGPathSegMovetoAbs { X = 50, Y = 150 });

        //   b) First quadratic curve (Q 100 50 150 150)
        segList.Add(new SVGPathSegCurvetoQuadraticAbs { X = 150, Y = 150, X1 = 100, Y1 = 50 });

        //   c) Smooth quadratic curve (T 250 150) – this is the class we are interested in
        var smoothSeg = new SVGPathSegCurvetoQuadraticSmoothAbs
        {
            X = 250,   // absolute X of the end point
            Y = 150    // absolute Y of the end point
        };
        segList.Add(smoothSeg);

        // 4. Assign the segment list to the <path> element
        path.PathSegList = segList;

        // 5. Save the SVG file
        doc.Save("smooth-quadratic.svg");
        Console.WriteLine("SVG created.");
    }
}
