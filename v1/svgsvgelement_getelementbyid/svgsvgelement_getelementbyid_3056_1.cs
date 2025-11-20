using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // 1. Load an SVG file into a Document.
        Document doc = new Document("sample.svg");   // sample.svg contains an element with id="myRect"

        // 2. The root <svg> element is exposed as SVGSVGElement.
        SVGSVGElement rootSvg = (SVGSVGElement)doc.RootElement;

        // 3. Search for an element with a specific id inside that <svg> fragment.
        Element found = rootSvg.GetElementById("myRect");

        if (found != null)
        {
            Console.WriteLine($"Element found: <{found.NodeName}> with id=\"myRect\"");
            // Example: change its fill colour (the element is an SVGRectElement in this case)
            if (found is SVGRectElement rect)
            {
                rect.SetAttribute("fill", "red");
            }
        }
        else
        {
            Console.WriteLine("No element with id='myRect' was found.");
        }

        // 4. (Optional) Save the modified SVG back to disk.
        doc.Save("sample_modified.svg");
    }
}
