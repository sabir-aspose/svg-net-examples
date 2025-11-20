using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg;
using Aspose.Svg.Saving;
using Aspose.Svg.Builder;   // PathBuilder lives here

class Program
{
    static void Main()
    {
        // 1️⃣ Create a PathBuilder and compose the path data.
        var pb = new PathBuilder();

        // Move to (10,10)
        pb.M(10, 10)

          // Line to (50,10)
          .L(50, 10)

          // Smooth quadratic Bezier to (80,40)
          // This uses the previous control point implicitly.
          .T(80, 40)

          // Close the sub‑path
          .Z();

        // 2️⃣ Get the final “d” attribute value.
        string pathData = pb.Build();   // e.g. "M10 10 L50 10 T80 40 Z"

        // 3️⃣ Build a tiny SVG document that contains the path.
        var doc = new SVGDocument();
        var svgRoot = (SVGSVGElement)doc.CreateElement("svg");
        svgRoot.SetAttribute("width", "100");
        svgRoot.SetAttribute("height", "100");
        doc.AppendChild(svgRoot);

        var path = (SVGPathElement)doc.CreateElement("path");
        path.SetAttribute("d", pathData);
        path.SetAttribute("stroke", "black");
        path.SetAttribute("fill", "none");
        svgRoot.AppendChild(path);

        // 4️⃣ Save the SVG to a file (optional – just to see the result).
        doc.Save("smooth-quadratic.svg", new SvgSaveOptions(SvgSaveType.Svg));
        Console.WriteLine($"Path data: {pathData}");
    }
}
