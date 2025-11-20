using System;
using Aspose.Svg;
using Aspose.Svg.Builder;          // contains the extension methods

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var svgDoc = new SVGDocument();

        // 2. Build a <path> element.
        //    The builder returned by AddPath() implements ISVGElementBuilder
        //    and IShapeAttributeSetter, so we can call PathLength on it.
        var pathBuilder = svgDoc.RootElement()
                               .AddPath()                     // creates <path>
                               .SetAttribute("d", "M10 10 L200 10 L200 150 Z"); // simple triangle

        // 3. Set the pathLength attribute (e.g., 500 user‑units).
        pathBuilder.PathLength(500);

        // 4. Save the SVG file.
        svgDoc.Save("PathLengthExample.svg");
    }
}
