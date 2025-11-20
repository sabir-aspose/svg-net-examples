using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new Document();

        // 2. Create a processing‑instruction node:
        //    target = "xml-stylesheet", data = "type=\"text/css\" href=\"style.css\""
        ProcessingInstruction pi = doc.CreateProcessingInstruction(
            "xml-stylesheet",
            "type=\"text/css\" href=\"style.css\"");

        // 3. Append the PI to the document (as a child of the document node)
        doc.AppendChild(pi);

        // 4. Read the node name via the NodeName property
        string nodeName = pi.NodeName;   // returns "xml-stylesheet"

        // 5. Output the result
        Console.WriteLine($"ProcessingInstruction.NodeName = \"{nodeName}\"");
    }
}
