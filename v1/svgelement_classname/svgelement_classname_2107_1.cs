using System;
using Aspose.Svg;                 // Core Aspose.SVG namespace
using Aspose.Svg.Dom;            // DOM classes (SVGDocument, SVGElement, …)

class Program
{
    static void Main()
    {
        // 1. Load an SVG file
        var doc = new SVGDocument("sample.svg");

        // 2. Find an element – here we look for the first <rect> element
        var rect = (SVGElement)doc.GetElementsByTagName("rect")[0];

        // 3. Read the value of its 'class' attribute
        SVGAnimatedString className = rect.ClassName;

        // 4. Output the class name (ToString() returns the underlying string)
        Console.WriteLine($"<rect> class attribute = \"{className}\"");
    }
}
