using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // 1. Load an existing SVG file
        Document doc = new Document("input.svg");

        // 2. Get the root <svg> element via DocumentElement
        Element root = doc.DocumentElement;
        Console.WriteLine($"Root element name: {root.NodeName}");

        // 3. Create a comment node
        Comment comment = doc.CreateComment("Added by DocumentElement demo");

        // 4. Insert the comment *before* the root element
        //    InsertBefore(newNode, referenceNode) is defined on Node
        doc.InsertBefore(comment, root);

        // 5. Save the modified SVG
        doc.Save("output.svg");
    }
}
