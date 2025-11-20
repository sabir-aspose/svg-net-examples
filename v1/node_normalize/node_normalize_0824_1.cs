using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // 1. Create a tiny SVG document in memory
        var doc = new SvgDocument();
        var svg = doc.CreateElement("svg");
        doc.AppendChild(svg);

        // 2. Add an element that contains two adjacent text nodes
        var textElem = doc.CreateElement("text");
        textElem.AppendChild(doc.CreateTextNode("Hello"));
        textElem.AppendChild(doc.CreateTextNode(" World"));   // adjacent Text node
        svg.AppendChild(textElem);

        // 3. Show the DOM before normalization
        Console.WriteLine("Before Normalize:");
        Console.WriteLine(doc.OuterXml);   // will contain two separate Text nodes

        // 4. Normalise the whole document (root node)
        doc.Normalize();   // merges the two Text nodes into one

        // 5. Show the DOM after normalization
        Console.WriteLine("\nAfter Normalize:");
        Console.WriteLine(doc.OuterXml);   // now a single Text node with "Hello World"
    }
}
