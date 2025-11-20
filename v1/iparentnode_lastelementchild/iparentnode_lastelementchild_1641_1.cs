using System;
using Aspose.Svg;                 // Core SVG classes
using Aspose.Svg.Dom;            // DOM interfaces (IParentNode, Element)

class Program
{
    static void Main()
    {
        // Load an SVG file (replace with your own path)
        Document svgDoc = new Document("sample.svg");

        // The Document class implements IParentNode, so we can use the interface directly
        IParentNode parent = svgDoc;

        // Get the last element child of the document (usually the root <svg> element)
        Element lastElem = parent.LastElementChild;

        if (lastElem != null)
        {
            // Element.LocalName is the tag name (e.g., "svg", "g", "path")
            Console.WriteLine($"Last element child tag: {lastElem.LocalName}");
        }
        else
        {
            Console.WriteLine("The document has no element children.");
        }
    }
}
