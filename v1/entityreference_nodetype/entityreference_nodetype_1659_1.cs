using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new Document();

        // 2. Add an entity reference named "myEntity"
        EntityReference entityRef = doc.CreateEntityReference("myEntity");

        // 3. Append the entity reference to the root <svg> element
        doc.DocumentElement.AppendChild(entityRef);

        // 4. Inspect the node type of the created EntityReference
        ushort nodeType = entityRef.NodeType;

        // 5. Output the result
        Console.WriteLine($"EntityReference.NodeName : {entityRef.NodeName}");
        Console.WriteLine($"EntityReference.NodeType : {nodeType}");
    }
}
