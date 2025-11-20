using System;
using Aspose.Svg;                 // Core SVG API
using Aspose.Svg.Dom;            // DOM classes (SVGMaskElement, etc.)

class Program
{
    static void Main()
    {
        // Load an SVG document that contains a <mask id="myMask"> element
        var doc = new SVGDocument("sample.svg");

        // Find the mask element (by id, tag, etc.)
        var mask = doc.GetElementById("myMask") as SVGMaskElement;
        if (mask == null)
        {
            Console.WriteLine("Mask element not found.");
            return;
        }

        // The RequiredExtensions property gives the list of URIs required by this mask
        SVGStringList required = mask.RequiredExtensions;

        // Print the extensions (the list may be empty)
        Console.WriteLine("requiredExtensions for <mask id=\"myMask\">:");
        foreach (string ext in required)
        {
            Console.WriteLine($"  {ext}");
        }
    }
}
