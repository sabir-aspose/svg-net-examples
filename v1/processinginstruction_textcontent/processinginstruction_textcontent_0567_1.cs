using System;
using Aspose.Svg.Dom;          // DOM classes (Document, ProcessingInstruction)
using Aspose.Svg;              // Root namespace (optional)

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new Document();

        // 2. Create a processing‑instruction node
        //    target = "xml-stylesheet", data = "type=\"text/css\" href=\"style.css\""
        ProcessingInstruction pi = doc.CreateProcessingInstruction(
            "xml-stylesheet",
            "type=\"text/css\" href=\"style.css\"");

        // 3. Read its current text content
        Console.WriteLine("Original PI data: " + pi.TextContent);

        // 4. Change the instruction data via TextContent
        pi.TextContent = "type=\"text/css\" href=\"newstyle.css\"";

        // 5. Attach the PI to the document (must be a child of the document)
        doc.AppendChild(pi);

        // 6. Save the SVG (the PI will appear at the top of the file)
        doc.Save("output.svg");

        Console.WriteLine("Modified PI data saved to output.svg");
    }
}
