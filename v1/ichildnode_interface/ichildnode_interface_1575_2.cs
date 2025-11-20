using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load an existing SVG file
        var doc = new Document("input.svg");

        // Find an element we want to delete – e.g. an element with id="myRect"
        var element = doc.GetElementById("myRect") as SvgElement;
        if (element == null)
        {
            Console.WriteLine("Element not found.");
            return;
        }

        // Cast the element to IChildNode and remove it from its parent
        if (element is IChildNode childNode)
        {
            childNode.Remove();          // <-- the only method defined by IChildNode
        }

        // Save the modified SVG
        doc.Save("output.svg");
        Console.WriteLine("Element removed and file saved.");
    }
}
