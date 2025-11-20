using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load an SVG document
        var doc = new SvgDocument();
        doc.Load("sample.svg");               // <-- your SVG file

        // The document root implements IParentNode, so we can query it
        // Find all <circle> elements (you can use any CSS selector)
        NodeList circles = doc.RootElement.QuerySelectorAll("circle");

        // Iterate the matched elements
        foreach (Element el in circles)
        {
            // Example: print the element's id attribute (if any)
            string id = el.GetAttribute("id");
            Console.WriteLine($"<circle> id = {id}");
        }
    }
}
