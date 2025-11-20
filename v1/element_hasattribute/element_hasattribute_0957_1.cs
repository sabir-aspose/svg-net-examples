using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load an SVG file (replace with your own path)
        var doc = new SvgDocument("sample.svg");

        // Get the first <rect> element in the document
        // GetElementsByTagName returns an HTMLCollection
        var rects = doc.GetElementsByTagName("rect");
        if (rects.Length == 0)
        {
            Console.WriteLine("No <rect> elements found.");
            return;
        }

        // Cast the first item to SvgElement (base class for all SVG elements)
        var rect = (SvgElement)rects.Item(0);

        // Check for the presence of the "fill" attribute
        bool hasFill = rect.HasAttribute("fill");

        Console.WriteLine($"<rect> has a 'fill' attribute: {hasFill}");

        // Optional: act on the result
        if (!hasFill)
        {
            // Add a default fill if it was missing
            rect.SetAttribute("fill", "#ff0000");   // red
            Console.WriteLine("Added default fill attribute.");
        }

        // Save the possibly‑modified SVG
        doc.Save("sample_modified.svg");
    }
}
