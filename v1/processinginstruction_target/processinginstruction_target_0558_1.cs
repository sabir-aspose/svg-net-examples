using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // 1. Load (or create) an SVG document.
        var doc = new Document();                     // empty SVG document

        // 2. Create a processing‑instruction node.
        //    Target = "myTarget", Data = "instruction data"
        ProcessingInstruction pi = doc.CreateProcessingInstruction(
            "myTarget", "instruction data");

        // 3. Append the PI to the document (as a child of the root element).
        doc.DocumentElement.AppendChild(pi);

        // 4. Read and display the target using the Target property.
        Console.WriteLine($"ProcessingInstruction target: {pi.Target}");

        // Optional: save the SVG to see the PI in the file.
        doc.Save("output.svg");
    }
}
