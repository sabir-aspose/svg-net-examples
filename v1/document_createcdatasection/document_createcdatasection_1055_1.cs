using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // 1. Create a new empty SVG document
        Document doc = new Document();

        // 2. Create the root <svg> element and add it to the document
        Element root = doc.CreateElement("svg");
        doc.AppendChild(root);

        // 3. Prepare some text that would normally need escaping
        string rawText = "<script>alert('Hello');</script>";

        // 4. Create a CDATA section that holds the raw text
        CDATASection cdata = doc.CreateCDATASection(rawText);

        // 5. Append the CDATA section to the root (or any other element)
        root.AppendChild(cdata);

        // 6. Save the SVG – the CDATA block will be written as <![CDATA[...]]>
        doc.Save("output.svg");
        Console.WriteLine("SVG with CDATA saved to output.svg");
    }
}
