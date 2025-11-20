using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new Document();

        // 2. Create a comment node – the text inside the comment
        Comment comment = doc.CreateComment("This is a generated comment");

        // 3. Attach the comment to the root <svg> element
        //    (the document’s DocumentElement is the <svg> node)
        doc.DocumentElement.AppendChild(comment);

        // 4. Optionally, change the comment text later
        comment.Data = "Updated comment text";

        // 5. Save the SVG – you will see the comment in the output file
        doc.Save("output.svg");
    }
}
