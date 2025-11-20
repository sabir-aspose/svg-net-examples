using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load an SVG document from a file (or any stream)
        var doc = new SVGDocument("sample.svg");

        // Get the root <svg> element
        Element root = doc.RootElement;

        // Does the root element have any attributes?
        bool hasAttrs = root.HasAttributes();
        Console.WriteLine($"Root element has attributes: {hasAttrs}");

        // If there are attributes, list their names and values
        if (hasAttrs)
        {
            foreach (var attrName in root.AttributeNames)
            {
                string value = root.GetAttribute(attrName);
                Console.WriteLine($"  {attrName} = \"{value}\"");
            }
        }
    }
}
