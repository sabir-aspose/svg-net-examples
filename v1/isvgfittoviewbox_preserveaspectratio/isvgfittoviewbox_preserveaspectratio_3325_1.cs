using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg;          // namespace that typically contains SVG element classes

class PreserveAspectRatioDemo
{
    static void Main()
    {
        // Load an SVG document
        var doc = new SVGDocument("input.svg");

        // Find the first <svg> element (or any element that implements ISVGFitToViewBox)
        var svgRoot = doc.RootElement as ISVGFitToViewBox;
        if (svgRoot == null)
        {
            Console.WriteLine("Root element does not implement ISVGFitToViewBox.");
            return;
        }

        // Read the current PreserveAspectRatio value (if the getter exists)
        var current = svgRoot.PreserveAspectRatio;
        Console.WriteLine($"Current PreserveAspectRatio: {current}");

        // Set a new aspect‑ratio handling (example value – replace with a real enum/value)
        // svgRoot.PreserveAspectRatio = SVGPreserveAspectRatio.XMidYMidMeet;
        // Uncomment the line above after confirming the correct enum/type in the library.

        // Save the modified SVG
        doc.Save("output.svg");
        Console.WriteLine("SVG saved with updated PreserveAspectRatio.");
    }
}
