using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new Document();

        // 2. Add a processing‑instruction node: <?xml-stylesheet type="text/css" href="style.css"?>
        ProcessingInstruction pi = doc.CreateProcessingInstruction(
            "xml-stylesheet",                     // target
            "type=\"text/css\" href=\"style.css\""); // data

        // 3. Append the PI to the document (as the first child)
        doc.AppendChild(pi);

        // 4. Read and display the node‑type code
        ushort nodeType = pi.NodeType;   // <-- the property we are interested in
        Console.WriteLine($"ProcessingInstruction.NodeType = {nodeType}");

        // 5. (Optional) Show the target and data for comparison
        Console.WriteLine($"Target = {pi.Target}");
        Console.WriteLine($"Data   = {pi.Data}");
    }
}
