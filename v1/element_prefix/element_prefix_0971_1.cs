using System;
using Aspose.Svg;               // Core API
using Aspose.Svg.Dom;           // DOM classes

class Program
{
    static void Main()
    {
        // Load an SVG document (any simple SVG will do)
        var doc = new SVGDocument("sample.svg");

        // Get the first <rect> element in the document
        var rect = (Element)doc.GetElementsByTagName("rect")[0];

        // Read the namespace prefix of that element
        string prefix = rect.Prefix;   // Element.Prefix (read‑only)

        // Show the result
        Console.WriteLine(
            prefix == null
                ? "The <rect> element has no namespace prefix."
                : $"The <rect> element prefix is: '{prefix}'");
    }
}
