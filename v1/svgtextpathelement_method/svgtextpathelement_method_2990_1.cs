using System;
using Aspose.Svg;
using Aspose.Svg.Dom;          // SVG DOM classes
using Aspose.Svg.Dom.Svg;      // SVG element classes

class Program
{
    static void Main()
    {
        // Load an SVG file that contains a <textPath> element
        var doc = new SVGDocument("sample.svg");

        // Find the first <textPath> element in the document
        var textPath = doc.GetElementsByTagName("textPath")[0] as SVGTextPathElement;
        if (textPath == null)
        {
            Console.WriteLine("No <textPath> element found.");
            return;
        }

        // Access the 'method' attribute via the Method property
        SVGAnimatedEnumeration method = textPath.Method;

        // The animated enumeration holds a base value (the static attribute value)
        // Print it – ToString() returns the enumeration name (e.g., "align")
        Console.WriteLine($"textPath method = {method.BaseVal}");
    }
}
