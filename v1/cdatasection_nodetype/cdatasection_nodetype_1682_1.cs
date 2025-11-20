using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        Document doc = new Document();

        // 2. Create a CDATA section node containing some text
        CDATASection cdata = doc.CreateCDATASection("<![CDATA[ <g>raw <text> </g> ]]>");

        // 3. Append the CDATA node to the document root (optional, just to have it in the tree)
        doc.RootElement.AppendChild(cdata);

        // 4. Read the node type
        ushort typeCode = cdata.NodeType;

        // 5. Compare it with the constant that represents a CDATA section
        if (typeCode == Node.CDATA_SECTION_NODE)
        {
            Console.WriteLine("The node is a CDATA section.");
        }
        else
        {
            Console.WriteLine($"Unexpected node type: {typeCode}");
        }

        // 6. (Optional) Show the raw CDATA text
        Console.WriteLine("CDATA content: " + cdata.Data);
    }
}
