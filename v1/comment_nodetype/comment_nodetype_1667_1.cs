using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // 1. Load or create an empty SVG document
        var doc = new Document();

        // 2. Create a comment node
        Comment comment = doc.CreateComment("This is a comment");

        // 3. Append the comment to the root <svg> element
        doc.DocumentElement.AppendChild(comment);

        // 4. Inspect the node type
        ushort type = comment.NodeType;               // <-- the property we are interested in
        Console.WriteLine($"Comment.NodeType = {type}");

        // 5. Compare with the predefined constant
        if (type == Node.COMMENT_NODE)
        {
            Console.WriteLine("The node is correctly identified as a COMMENT_NODE.");
        }

        // (Optional) Save the SVG to see the comment in the file
        doc.Save("output.svg");
    }
}
