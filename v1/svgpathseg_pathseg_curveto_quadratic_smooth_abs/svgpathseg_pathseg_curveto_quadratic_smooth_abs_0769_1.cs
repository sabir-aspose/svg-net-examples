using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Builder;
using Aspose.Svg.Paths;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new SVGDocument();

        // 2. Build the path data: M 50,150  T 150,50
        //    - MoveTo (absolute) to start point (50,150)
        //    - T (absolute smooth quadratic) to end point (150,50)
        PathBuilder builder = new PathBuilder();
        builder.M(50, 150)          // MoveTo
               .T(150, 50);         // Smooth Quadratic Bezier Curve To (absolute)

        // 3. Create the <path> element and assign the built data
        var path = (SVGPathElement)doc.CreateElement("path");
        path.SetAttribute("d", builder.ToString());   // "M50,150T150,50"
        path.SetAttribute("stroke", "black");
        path.SetAttribute("fill", "none");
        doc.RootElement.AppendChild(path);

        // 4. (Optional) Show the segment type constant – useful if you inspect
        //    the path segments manually.
        ushort segType = SVGPathSeg.PATHSEG_CURVETO_QUADRATIC_SMOOTH_ABS;
        Console.WriteLine($"Segment type constant value: {segType}");

        // 5. Save the SVG file
        doc.Save("smooth-quadratic.svg");
    }
}
