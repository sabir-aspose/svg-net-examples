using System;
using Aspose.Svg;
using Aspose.Svg.Builder;          // PathBuilder
using Aspose.Svg.Dom;              // SVGDocument, SVGPathElement

class Program
{
    static void Main()
    {
        // 1️⃣  Create a new SVG document.
        var doc = new SVGDocument();

        // 2️⃣  Build a path:
        //    M 10,10          – move to (10,10)
        //    Q 30,0 40,20     – absolute quadratic Bézier (control (30,0), end (40,20))
        //    t 30,10          – relative smooth quadratic Bézier (end = current + (30,10))
        var builder = new PathBuilder()
            .M(10, 10)                 // MoveTo (absolute)
            .Q(30, 0, 40, 20)          // Quadratic Bézier (absolute)
            .Tr(30, 10);               // **relative smooth quadratic** (t)

        // 3️⃣  Create the <path> element and assign the built data.
        var path = (SVGPathElement)doc.CreateElement("path");
        path.SetAttribute("d", builder.ToString());   // path data string
        path.SetAttribute("stroke", "black");
        path.SetAttribute("fill", "none");

        // 4️⃣  Add the path to the document.
        doc.RootElement.AppendChild(path);

        // 5️⃣  Show the constant value (for reference/debugging).
        Console.WriteLine($"Constant value: {SVGPathSeg.PATHSEG_CURVETO_QUADRATIC_SMOOTH_REL}");

        // 6️⃣  Save the SVG file.
        doc.Save("smooth-quadratic.svg");
    }
}
