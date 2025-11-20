using System;
using System.IO;
using System.Text;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // A tiny SVG document with three child elements.
        string svg = @"
        <svg xmlns='http://www.w3.org/2000/svg'>
            <rect width='100' height='100' fill='red'/>
            <circle cx='150' cy='50' r='40' fill='green'/>
            <text x='10' y='150'>Last element</text>
        </svg>";

        // Load the SVG into an Aspose.SVG Document.
        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(svg));
        Document doc = new Document(stream);

        // The Document itself implements IParentNode, so we can use
        // the LastElementChild property directly on the root element.
        Element lastChild = doc.LastElementChild;   // <-- the <text> element

        if (lastChild != null)
        {
            Console.WriteLine($"Tag of the last child element: {lastChild.LocalName}");
            // Output: Tag of the last child element: text
        }
        else
        {
            Console.WriteLine("The element has no child elements.");
        }
    }
}
