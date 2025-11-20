using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        Document doc = new Document();

        // 2. Open a file stream for writing the SVG content.
        using (FileStream fs = new FileStream("example.svg",
                                               FileMode.Create,
                                               FileAccess.Write))
        {
            // 3. Open the document’s internal writer on the stream.
            //    (The Open method is part of the Document API – it prepares the stream for Write/WriteLn.)
            doc.Open(fs);

            // 4. Write raw SVG markup line‑by‑line.
            doc.WriteLn("<?xml version=\"1.0\" encoding=\"UTF-8\"?>");
            doc.WriteLn("<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"200\" height=\"200\">");
            doc.WriteLn("  <circle cx=\"100\" cy=\"100\" r=\"80\" fill=\"orange\" />");
            doc.WriteLn("</svg>");

            // 5. The using‑block disposes the stream, which also finalises the document.
        }

        Console.WriteLine("SVG file 'example.svg' has been created.");
    }
}
