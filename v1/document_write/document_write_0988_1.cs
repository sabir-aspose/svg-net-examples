using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Dom;

class WriteExample
{
    static void Main()
    {
        // 1. Create an empty SVG document
        Document doc = new Document();

        // 2. Open a file stream for writing the SVG content
        using (FileStream fs = new FileStream("output.svg", FileMode.Create, FileAccess.Write))
        {
            // 3. Attach the stream to the document
            doc.Open(fs);

            // 4. Write raw SVG markup into the document stream
            doc.Write(
                "<?xml version=\"1.0\" encoding=\"UTF-8\"?>",
                "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"200\" height=\"200\">",
                "  <circle cx=\"100\" cy=\"100\" r=\"80\" fill=\"orange\" />",
                "</svg>"
            );

            // 5. Close the document (flushes the stream)
            doc.Close();
        }

        Console.WriteLine("SVG written to output.svg");
    }
}
