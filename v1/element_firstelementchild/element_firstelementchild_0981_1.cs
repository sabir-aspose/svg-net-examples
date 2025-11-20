using System;
using Aspose.Svg;               // Core SVG classes
using Aspose.Svg.Dom;           // DOM classes (Element, Document, …)

class Program
{
    static void Main()
    {
        // Load an SVG file (any valid SVG will do)
        Document svgDoc = new Document("sample.svg");

        // The root <svg> element
        Element root = svgDoc.DocumentElement;

        // Get the first child element of <svg>
        Element firstChild = root.FirstElementChild;

        if (firstChild != null)
        {
            Console.WriteLine($"First child tag: {firstChild.TagName}");
            Console.WriteLine($"Id attribute (if any): {firstChild.Id}");
        }
        else
        {
            Console.WriteLine("The <svg> element has no child elements.");
        }
    }
}
