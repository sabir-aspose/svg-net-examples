using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Traversal.Filters;

class Program
{
    static void Main()
    {
        // 1. Create a simple SVG document
        var svgDoc = new SVGDocument();
        var root = svgDoc.RootElement;               // <svg> element

        // 2. Create an EntityReference node (entity node)
        var entityRef = svgDoc.CreateEntityReference("myEntity");

        // 3. Append the entity node to the SVG root
        root.AppendChild(entityRef);

        // 4. Check the node type
        ushort type = entityRef.NodeType;            // returns the node type code
        bool isEntity = type == Node.ENTITY_NODE;    // compare with the constant

        Console.WriteLine($"EntityReference.NodeType = {type}");
        Console.WriteLine($"Is it an ENTITY_NODE? {isEntity}");

        // 5. (optional) Save the SVG so you can inspect it
        svgDoc.Save("output.svg");
    }
}
