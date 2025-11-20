using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Traversal;   // for IElementTraversal (Element implements it)

class Program
{
    static void Main()
    {
        // A tiny SVG with two sibling elements: <rect> and <circle>
        string svg = @"
        <svg xmlns='http://www.w3.org/2000/svg'>
            <rect id='r1' width='100' height='100' fill='red'/>
            <circle id='c1' cx='150' cy='50' r='40' fill='blue'/>
        </svg>";

        // Load the SVG into an Aspose.SVG Document
        Document doc = new Document(svg);

        // Select the second child element (<circle>)
        // QuerySelectorAll returns a NodeList; we take the element at index 1
        Element second = (Element)doc.QuerySelectorAll("svg > *")[1];

        // Get its previous element sibling – this should be the <rect>
        Element previous = second.PreviousElementSibling;

        // Simple check – print the id of the previous element (or indicate none)
        if (previous != null)
        {
            // The Element class implements IElementTraversal, so we can use GetAttribute
            string id = previous.GetAttribute("id");
            Console.WriteLine($"Previous sibling id: {id}");
        }
        else
        {
            Console.WriteLine("The element has no previous element sibling.");
        }
    }
}
