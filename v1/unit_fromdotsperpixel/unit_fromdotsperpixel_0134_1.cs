using System;
using Aspose.Svg;               // core SVG types
using Aspose.Svg.Drawing;      // Unit, Resolution, etc.

class Program
{
    static void Main()
    {
        // Create a resolution of 2.5 dots‑per‑pixel
        Resolution res = Unit.FromDotsPerPixel(2.5);

        // Show the created object (Resolution overrides ToString())
        Console.WriteLine($"Resolution: {res}");

        // Example of applying the resolution to an SVG document
        // (the document itself is not required for the API call,
        //  but this shows a typical use‑case)
        var doc = new SvgDocument();
        doc.Root.Attributes["resolution"] = res.ToString();

        // Save the SVG (optional)
        doc.Save("output.svg");
    }
}
