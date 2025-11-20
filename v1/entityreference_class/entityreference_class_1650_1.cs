using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new Document();

        // 2. Create a simple <svg> root element
        var svg = doc.CreateElementNS("http://www.w3.org/2000/svg", "svg");
        doc.AppendChild(svg);

        // 3. Create an EntityReference named "myEntity"
        //    (the entity itself would normally be declared in a DTD)
        EntityReference er = doc.CreateEntityReference("myEntity");

        // 4. Add the EntityReference to the SVG tree
        svg.AppendChild(er);

        // 5. Inspect some properties
        Console.WriteLine($"Node type: {er.NodeType}");          // shows the numeric code for EntityReference
        Console.WriteLine($"Local name: {er.LocalName}");       // "myEntity"
        Console.WriteLine($"Has children? {er.ChildNodes.Count > 0}");

        // 6. (Optional) If you know the entity’s content, you can add it manually
        //    e.g., a <text> element that the reference should expand to.
        var text = doc.CreateElementNS("http://www.w3.org/2000/svg", "text");
        text.SetAttribute("x", "10");
        text.SetAttribute("y", "20");
        text.TextContent = "Hello from entity";
        er.AppendChild(text);

        // 7. Save the SVG (for verification)
        doc.Save("output.svg");
    }
}
