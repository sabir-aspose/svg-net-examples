using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new Document();

        // 2. Add a comment node to the document.
        Comment comment = doc.CreateComment("Initial comment");
        doc.DocumentElement?.AppendChild(comment);

        // 3. Read the comment text via TextContent.
        Console.WriteLine("Original comment: " + comment.TextContent);

        // 4. Change the comment text – the old text is replaced.
        comment.TextContent = "Updated comment text";

        // 5. Verify the change.
        Console.WriteLine("After update: " + comment.TextContent);

        // (Optional) Save the SVG to see the comment in the file.
        doc.Save("output.svg");
    }
}
