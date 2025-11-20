using System.Collections.Generic;
using Aspose.Svg;
using Aspose.Svg.Paths;

class Program
{
    static void Main()
    {
        // 1. Create a smooth‑cubic‑Bezier segment (absolute “S” command)
        var smoothCubic = new SVGPathSegCurvetoCubicSmoothAbs
        {
            // end point of the segment
            X = 200,               // absolute X coordinate
            Y = 150,               // absolute Y coordinate

            // second control point (the first one is calculated automatically)
            X2 = 180,              // absolute X of the second control point
            // Y2 is the same as Y because the property name is just “Y”
            Y = 150
        };

        // 2. Put the segment into a path‑segment list
        var segList = new SVGPathSegList(new List<SVGPathSeg> { smoothCubic });

        // 3. (Optional) assign the list to a <path> element – here we just show the
        //    generated “d” attribute value for illustration.
        string pathData = segList.ToString();   // produces something like "S 180 150 200 150"
        System.Console.WriteLine($"Path data: {pathData}");
    }
}
