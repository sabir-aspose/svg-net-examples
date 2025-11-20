using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // 1. Create a new empty SVG document
        var doc = new Document();

        // 2. Create a Text node containing the string "Hello, Aspose.SVG!"
        Text txtNode = doc.CreateTextNode("Hello, Aspose.SVG!");

        // 3. (optional) change the text after creation
        txtNode.Data = "Hello, Aspose.SVG – updated!";

        // 4. Append the text node to the root <svg> element
        //    The root element is the first child of the document.
        var root = doc.DocumentElement;               // <svg> element
        root.AppendChild(txtNode);                    // <svg>…Hello…</svg>

        // 5. Save the result
        doc.Save("output.svg");
        Console.WriteLine("SVG saved with text node.");
    }
}
