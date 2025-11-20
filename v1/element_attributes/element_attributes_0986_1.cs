using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load an SVG document (replace with your own file path)
        var doc = new SVGDocument("sample.svg");

        // Find the first <rect> element in the document
        var rect = doc.GetElementsByTagName("rect")[0] as SVGElement;
        if (rect == null)
        {
            Console.WriteLine("No <rect> element found.");
            return;
        }

        // 1️⃣ Check whether the element has any attributes
        if (!rect.HasAttributes)
        {
            Console.WriteLine("<rect> has no attributes.");
            return;
        }

        // 2️⃣ Get all attribute names
        string[] names = rect.GetAttributeNames();

        // 3️⃣ Iterate and print each attribute name/value
        Console.WriteLine("<rect> attributes:");
        foreach (var name in names)
        {
            // Retrieve the attribute value by name
            string value = rect.GetAttribute(name);
            Console.WriteLine($"  {name} = \"{value}\"");
        }

        // Example of reading a specific attribute directly
        string width = rect.GetAttribute("width");
        Console.WriteLine($"\nWidth attribute value: {width}");
    }
}
