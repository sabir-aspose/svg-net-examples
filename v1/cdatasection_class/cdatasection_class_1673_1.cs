using System;
using Aspose.Svg;                 // Core namespace
using Aspose.Svg.Dom;            // DOM classes (Document, CDATASection, etc.)

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new Document();

        // 2. Create a CDATA section that contains characters that would otherwise be markup
        CDATASection cdata = doc.CreateCDATASection("<script>alert('Hello');</script>");

        // 3. Append the CDATA node to the root <svg> element
        doc.DocumentElement.AppendChild(cdata);

        // 4. (Optional) read back the stored text
        Console.WriteLine("CDATA node name : " + cdata.NodeName);   // "#cdata-section"
        Console.WriteLine("CDATA node type : " + cdata.NodeType);   // Node.CDATA_SECTION_NODE
        Console.WriteLine("CDATA content   : " + cdata.Data);

        // 5. Save the SVG – the CDATA block will be written exactly as created
        doc.Save("output.svg");
    }
}
