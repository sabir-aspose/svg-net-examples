using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        Document doc = new Document();

        // 2. Create a comment node with some initial text.
        Comment comment = doc.CreateComment("Initial comment");

        // 3. Append the comment to the root <svg> element.
        doc.RootElement.AppendChild(comment);

        // 4. Read the comment text via NodeValue.
        Console.WriteLine("Original comment: " + comment.NodeValue);

        // 5. Change the comment text using NodeValue.
        comment.NodeValue = "Updated comment text";

        // 6. Verify the change.
        Console.WriteLine("Modified comment: " + comment.NodeValue);

        // (Optional) Save the SVG to see the comment in the file.
        doc.Save("output.svg");
    }
}
