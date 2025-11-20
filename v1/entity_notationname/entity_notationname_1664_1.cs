using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load an SVG file that contains a DTD with an unparsed entity.
        // (Replace "sample.svg" with your own file.)
        var document = new SVGDocument("sample.svg");

        // Assume the document’s DOCTYPE defines an entity named "myImage".
        // The Entity object can be obtained from the document’s Doctype.
        // (The exact API to retrieve the entity is not shown in the docs,
        //  but once you have an Entity instance you can read NotationName.)
        Entity entity = document.Doctype.Entities["myImage"];   // <-- illustrative

        // For an unparsed entity this returns the notation name (e.g., "png").
        // For a parsed entity it returns null.
        string notation = entity.NotationName;

        Console.WriteLine($"Entity \"{entity.NodeName}\" notation: {notation ?? "null"}");
    }
}
