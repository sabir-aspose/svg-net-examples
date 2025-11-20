using System;
using Aspose.Svg;
using Aspose.Svg.Paths;

class Program
{
    static void Main()
    {
        // 1. Load an empty SVG document (or create a new one)
        var doc = new SVGDocument();

        // 2. Create a <path> element
        var path = doc.CreateElement("path") as SVGPathElement;

        // 3. Build a segment list manually
        var segList = new SVGPathSegList();

        //   a) Move to (10,10) – absolute "M"
        var move = path.CreateSVGPathSegMovetoAbs(10f, 10f);
        segList.Add(move);

        //   b) Line to (100,10) – absolute "L"
        var line = path.CreateSVGPathSegLinetoAbs(100f, 10f);
        segList.Add(line);

        //   c) (If the cubic‑curve method were available you would do:)
        //      var cubic = path.CreateSVGPathSegCurvetoCubicAbs(
        //                     ctrlX1, ctrlY1, ctrlX2, ctrlY2, endX, endY);
        //      segList.Add(cubic);

        // 4. Assign the segment list to the path's "d" attribute
        path.PathSegList = segList;

        // 5. Append the path to the SVG root
        doc.RootElement.AppendChild(path);

        // 6. Save the SVG file
        doc.Save("output.svg");
    }
}
