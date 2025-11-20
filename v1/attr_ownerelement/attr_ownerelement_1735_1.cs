using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // 1. Load an SVG document
        var doc = new SVGDocument("sample.svg");   // sample.svg must exist

        // 2. Get the first <rect> element (any element works)
        Element rect = doc.RootElement.GetElementsByTagName("rect")[0];

        // 3. Obtain an attribute node from the element.
        //    Here we take the first attribute in the collection.
        //    (The Attributes collection returns Attr objects.)
        Attr attr = rect.Attributes[0];

        // 4. Use OwnerElement to find the element that owns this attribute
        Element owner = attr.OwnerElement;

        // 5. Show the result
        Console.WriteLine($"Attribute name : {attr.Name}");
        Console.WriteLine($"Attribute value: {attr.Value}");
        Console.WriteLine($"Owned by element: {owner?.NodeName ?? "null"}");
    }
}
