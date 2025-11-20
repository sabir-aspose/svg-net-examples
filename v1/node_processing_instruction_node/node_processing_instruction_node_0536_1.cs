using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Traversal.Filters;

class Program
{
    static void Main()
    {
        // 1. Load (or create) an SVG document.
        var doc = new Document();                     // empty SVG document

        // 2. Create a processing‑instruction node.
        //    target = "xml-stylesheet", data = "type=\"text/css\" href=\"style.css\""
        ProcessingInstruction pi = doc.CreateProcessingInstruction(
                                        "xml-stylesheet",
                                        "type=\"text/css\" href=\"style.css\"");

        // 3. Append the PI to the document (as a child of the root element).
        doc.DocumentElement.AppendChild(pi);

        // 4. Verify the node type using the constant.
        if (pi.NodeType == Node.PROCESSING_INSTRUCTION_NODE)
        {
            Console.WriteLine("Node is a processing‑instruction.");
            Console.WriteLine($"Target : {pi.Target}");
            Console.WriteLine($"Data   : {pi.Data}");
        }

        // 5. Save the SVG (optional – shows that the PI is persisted).
        doc.Save("output.svg");
    }
}
