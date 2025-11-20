using System;
using Aspose.Svg;
using Aspose.Svg.Paths;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new SVGDocument();

        // 2. Create a <path> element
        var path = doc.CreateElement("path") as SVGPathElement;

        // 3. Build a path segment list
        var segList = new SVGPathSegList();

        //   a) Move to the start point (10,10)
        segList.Add(new SVGPathSegMovetoAbs { X = 10, Y = 10 });

        //   b) Add an absolute cubic‑Bézier curve
        var cubic = new SVGPathSegCurvetoCubicAbs
        {
            // control point 1
            X1 = 20, Y1 = 0,
            // control point 2
            X2 = 40, Y2 = 20,
            // **end point** – this is the X property we are interested in
            X = 50, Y = 30
        };
        segList.Add(cubic);

        // 4. Assign the segment list to the path's "d" attribute
        path.SetAttribute("d", segList.ToString());

        // 5. Add the path to the SVG document and save
        doc.RootElement.AppendChild(path);
        doc.Save("cubic-curve.svg");
    }
}
