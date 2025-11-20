using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // 1. Load an SVG document.
        var doc = new Document("sample.svg");   // sample.svg is any valid SVG file

        // 2. Find every <circle> element that has a red fill.
        //    The selector follows normal CSS syntax.
        NodeList redCircles = doc.QuerySelectorAll("circle[fill='red']");

        // 3. Iterate over the matched elements.
        foreach (Element elem in redCircles)
        {
            // Example: print the element's "id" attribute (if present)
            string id = elem.GetAttribute("id");
            Console.WriteLine($"Found red circle with id: {id}");
        }

        // 4. (Optional) Save the document after any modifications.
        // doc.Save("output.svg");
    }
}
