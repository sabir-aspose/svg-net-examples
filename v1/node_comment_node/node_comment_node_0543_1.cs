using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        Document doc = new Document();

        // 2. Create a comment node
        Comment comment = doc.CreateComment("This is a comment created with Aspose.SVG");

        // 3. Append the comment to the document root (<svg> element)
        doc.DocumentElement.AppendChild(comment);

        // 4. Verify the node type using Node.COMMENT_NODE
        if (comment.NodeType == Node.COMMENT_NODE)
        {
            Console.WriteLine("Node is a COMMENT_NODE");
            Console.WriteLine("Comment text: " + comment.NodeValue);
        }

        // 5. Save the SVG (optional – shows the comment in the file)
        doc.Save("output.svg");
    }
}
