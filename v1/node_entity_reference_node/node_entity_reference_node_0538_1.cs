using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Traversal.Filters;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new Document();

        // 2. Create the root <svg> element and add it to the document
        var svg = doc.CreateElementNS("http://www.w3.org/2000/svg", "svg");
        doc.AppendChild(svg);

        // 3. Create an EntityReference node named "myEntity"
        EntityReference entityRef = doc.CreateEntityReference("myEntity");

        // 4. Append the entity reference to the <svg> element
        svg.AppendChild(entityRef);

        // 5. Check the node type
        bool isEntityReference = entityRef.NodeType == Node.ENTITY_REFERENCE_NODE;
        Console.WriteLine($"Node type is ENTITY_REFERENCE_NODE: {isEntityReference}");

        // (optional) Save the SVG to see the result
        doc.Save("output.svg");
    }
}
