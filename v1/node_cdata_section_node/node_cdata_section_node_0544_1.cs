using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        Document doc = new Document();

        // 2. Create a CDATA section node with some raw text
        CDATASection cdata = doc.CreateCDATASection("raw <svg> content & characters");

        // 3. Append the CDATA node to the root <svg> element
        doc.DocumentElement.AppendChild(cdata);

        // 4. Verify the node type using Node.CDATA_SECTION_NODE
        bool isCdata = cdata.NodeType == Node.CDATA_SECTION_NODE;
        Console.WriteLine($"Node is CDATA section: {isCdata}");   // prints True

        // 5. Save the SVG (the CDATA will be written as <![CDATA[...]]>)
        doc.Save("output.svg");
    }
}
