using System;
using Aspose.Svg.Dom;          // DOM classes (Element, Attr, etc.)
using Aspose.Svg;              // Core namespace (Document, etc.)

class AttrSpecifiedDemo
{
    static void Main()
    {
        // Load an SVG document (the file contains <circle r="50"/> – no fill attribute)
        var doc = new Document("sample.svg");

        // Get the first <circle> element
        var circle = (Element)doc.GetElementsByTagName("circle")[0];

        // Add a new attribute "fill" with value "green"
        circle.SetAttributeNS(null, "fill", "green");

        // Retrieve the Attr object for "fill"
        Attr fillAttr = (Attr)circle.Attributes.GetNamedItem("fill");

        // Show the attribute name, value and whether it was explicitly specified
        Console.WriteLine($"Name      : {fillAttr.Name}");
        Console.WriteLine($"Value     : {fillAttr.Value}");
        Console.WriteLine($"Specified : {fillAttr.Specified}");   // → True

        // Remove the attribute again
        circle.RemoveAttribute("fill");

        // After removal the attribute object still exists, but Specified becomes false
        Console.WriteLine($"Specified after removal : {fillAttr.Specified}"); // → False
    }
}
