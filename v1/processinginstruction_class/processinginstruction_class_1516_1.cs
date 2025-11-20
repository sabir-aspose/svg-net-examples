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

        // 3. The Target property is read‑only – it returns the name we passed
        Console.WriteLine($"PI target : {pi.Target}");

        // 4. The Data property can be read or changed
        Console.WriteLine($"PI data   : {pi.Data}");
        pi.Data = "type=\"text/css\" href=\"newstyle.css\"";

        // 5. Insert the processing‑instruction before the root <svg> element
        //    (the document element is the first child of the document)
        var root = doc.DocumentElement;               // <svg> element
        doc.InsertBefore(pi, root);                   // <?xml-stylesheet …?> placed at the top

        // 6. Save the SVG to verify the instruction is present
        doc.Save("output.svg");
    }
}
