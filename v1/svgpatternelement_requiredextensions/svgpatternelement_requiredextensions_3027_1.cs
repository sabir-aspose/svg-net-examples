using System;
using Aspose.Svg;
using Aspose.Svg.Dom;          // for SVGDocument, SVGPatternElement
using Aspose.Svg.Dom.Svg;      // for SVGStringList

class Program
{
    static void Main()
    {
        // Load an SVG file that contains a <pattern> element.
        var doc = new SVGDocument("pattern-example.svg");

        // Find the first <pattern> element in the document.
        var pattern = doc.GetElementsByTagName("pattern")[0] as SVGPatternElement;
        if (pattern == null)
        {
            Console.WriteLine("No <pattern> element found.");
            return;
        }

        // Read the requiredExtensions attribute.
        SVGStringList extensions = pattern.RequiredExtensions;

        // The list may be empty if the attribute is not present.
        if (extensions.Count == 0)
        {
            Console.WriteLine("<pattern> does not declare any required extensions.");
        }
        else
        {
            Console.WriteLine("<pattern> requires the following extensions:");
            foreach (string ext in extensions)
            {
                Console.WriteLine($"  - {ext}");
            }
        }
    }
}
