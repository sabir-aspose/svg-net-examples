using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new Document();

        // 2. Create a comment node
        Comment comment = doc.CreateComment("This is a sample comment");

        // 3. Append the comment to the root <svg> element
        doc.DocumentElement.AppendChild(comment);

        // 4. Read the node name – it will be "#comment"
        string nodeName = comment.NodeName;
        Console.WriteLine($"Comment.NodeName = {nodeName}");

        // 5. (optional) Save the SVG to see the comment in the file
        doc.Save("output.svg");
    }
}
