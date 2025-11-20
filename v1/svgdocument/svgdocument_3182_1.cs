using System;
using Aspose.Svg;                 // Core namespace
using Aspose.Svg.Dom;             // For Document‑related types (if needed)

class Program
{
    static void Main()
    {
        // 1. Load an SVG file (plain .svg or .svgz) into an SVGDocument.
        //    The constructor that takes a file path is the simplest way.
        SVGDocument doc = new SVGDocument("sample.svg");   // or "sample.svgz"

        // 2. Get the root <svg> element.
        SVGSVGElement root = doc.RootElement;

        // 3. Read a few useful properties from the root element.
        Console.WriteLine($"Width  : {root.Width.BaseVal.Value}");
        Console.WriteLine($"Height : {root.Height.BaseVal.Value}");
        Console.WriteLine($"ViewBox: {root.ViewBox.BaseVal.X} {root.ViewBox.BaseVal.Y} " +
                          $"{root.ViewBox.BaseVal.Width} {root.ViewBox.BaseVal.Height}");

        // 4. (Optional) Walk through child elements – here we just count them.
        Console.WriteLine($"Number of direct child elements: {root.ChildElementCount}");

        // 5. When finished, dispose the document (it implements IDisposable).
        doc.Dispose();
    }
}
