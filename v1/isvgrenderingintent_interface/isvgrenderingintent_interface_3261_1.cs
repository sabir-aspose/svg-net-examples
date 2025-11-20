using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load an SVG file
        var doc = new SVGDocument("input.svg");

        // Walk through every element in the document
        foreach (SVGElement element in doc.GetElementsByTagName("*"))
        {
            // Does this element support the 'rendering-intent' attribute?
            if (element is ISVGRenderingIntent)
            {
                // Example: read the current value (if any)
                string intent = element.GetAttribute("rendering-intent");
                Console.WriteLine($"{element.NodeName} – rendering-intent: {intent}");

                // Example: set a new value
                element.SetAttribute("rendering-intent", "relative-colorimetric");
            }
        }

        // Save the modified SVG (optional)
        doc.Save("output.svg");
    }
}
