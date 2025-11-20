using System;
using Aspose.Svg;                 // Core Aspose.SVG namespace
using Aspose.Svg.Dom;             // DOM‑related types (SVGSVGElement, SVGAngle)

class Program
{
    static void Main()
    {
        // 1. Load (or create) an SVG document – we only need the root <svg> element.
        //    Any valid SVG file works; here we assume "sample.svg" exists.
        var doc   = new SVGDocument("sample.svg");
        var root  = (SVGSVGElement)doc.RootElement;   // the <svg> element

        // 2. Create a standalone SVGAngle object.
        SVGAngle angle = root.CreateSVGAngle();        // value = 0° (unit‑less)

        // 3. Show the default value.
        Console.WriteLine($"Created angle: {angle.ToString()}");   // -> "0"

        // (Optional) You could now assign this angle to an attribute, e.g.:
        // root.SetAttribute("rotate", angle.ToString() + "deg");
    }
}
