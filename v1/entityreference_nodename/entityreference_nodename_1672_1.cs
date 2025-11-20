using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new Document();

        // 2. Create an EntityReference named "myEntity".
        //    The name is passed to CreateEntityReference(string name).
        EntityReference entityRef = doc.CreateEntityReference("myEntity");

        // 3. The NodeName property now holds the entity name.
        Console.WriteLine($"EntityReference.NodeName = {entityRef.NodeName}");

        // 4. (Optional) Show the node type – it is always the code for an entity reference.
        Console.WriteLine($"EntityReference.NodeType = {entityRef.NodeType}");
    }
}
