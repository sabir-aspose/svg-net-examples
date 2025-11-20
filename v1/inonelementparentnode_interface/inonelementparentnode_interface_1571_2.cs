using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load an SVG file into a Document (Document implements INonElementParentNode)
        Document svgDoc = new Document("sample.svg");

        // Use the INonElementParentNode method to find an element by its id
        // (the Document itself can be used because it implements the interface)
        Element rect = ((INonElementParentNode)svgDoc).GetElementById("myRect");

        if (rect != null)
        {
            Console.WriteLine($"Found element: <{rect.NodeName}> with id='myRect'");
        }
        else
        {
            Console.WriteLine("Element with id='myRect' was not found.");
        }
    }
}
