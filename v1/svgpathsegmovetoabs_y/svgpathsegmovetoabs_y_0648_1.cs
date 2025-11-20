using System;
using Aspose.Svg;
using Aspose.Svg.Paths;

class Program
{
    static void Main()
    {
        // 1. Load an SVG that contains a <path> element.
        var doc = new SVGDocument("sample.svg");

        // 2. Find the first <path> element.
        var pathElement = (SVGPathElement)doc.GetElementsByTagName("path")[0];

        // 3. Get the list of path segments.
        SVGPathSegList segList = pathElement.PathSegList;

        // 4. The first segment of a typical path is a Moveto (M) command.
        //    Cast it to SVGPathSegMovetoAbs to access X and Y.
        var moveSeg = (SVGPathSegMovetoAbs)segList[0];

        // 5. Read the original Y coordinate.
        Console.WriteLine($"Original Y = {moveSeg.Y}");

        // 6. Change the Y coordinate – move the start point 50 units down.
        moveSeg.Y += 50;

        // 7. Save the modified SVG.
        doc.Save("sample_modified.svg");
    }
}
