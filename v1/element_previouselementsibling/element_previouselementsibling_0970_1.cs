using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // 1. Create a tiny SVG document in memory.
        Document doc = new Document();                     // empty SVG document
        Element root = doc.CreateElement("svg");           // <svg> root element
        doc.AppendChild(root);                             // attach root to the document

        // 2. Add two sibling elements: <rect> and <circle>.
        Element rect   = doc.CreateElement("rect");        // first sibling
        Element circle = doc.CreateElement("circle");      // second sibling

        root.AppendChild(rect);    // <svg><rect/></svg>
        root.AppendChild(circle);  // <svg><rect/><circle/></svg>

        // 3. Use PreviousElementSibling on the second element.
        Element previous = circle.PreviousElementSibling; // should be the <rect> element

        // 4. Show the result.
        if (previous != null)
        {
            Console.WriteLine($"Previous sibling tag: {previous.NodeName}");
        }
        else
        {
            Console.WriteLine("The element has no previous element sibling.");
        }
    }
}
