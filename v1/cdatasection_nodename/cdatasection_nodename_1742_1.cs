using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new Document();

        // 2. Create a CDATA section that contains some raw text
        CDATASection cdata = doc.CreateCDATASection("<![CDATA[ <g id=\"raw\">...</g> ]]>");

        // 3. Append the CDATA node to the document root (or any element you like)
        doc.DocumentElement.AppendChild(cdata);

        // 4. Read the node name – this is what NodeName returns
        string nodeName = cdata.NodeName;   // expected "#cdata-section"

        // 5. Output the result
        Console.WriteLine($"Node type: {cdata.NodeType}"); // shows the numeric node type
        Console.WriteLine($"Node name: {nodeName}");
        Console.WriteLine($"Node value: {cdata.NodeValue}");
    }
}
