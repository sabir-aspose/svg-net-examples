using System;
using Aspose.Svg;                 // core Aspose.SVG types
using Aspose.Svg.Dom;             // DOM classes (Element, HTMLCollection, …)

class Program
{
    static void Main()
    {
        // Load an SVG file
        var doc = new SvgDocument("sample.svg");

        // The root <svg> element
        Element root = doc.RootElement;

        // Namespace used by SVG elements
        const string svgNs = "http://www.w3.org/2000/svg";

        // Get every <rect> element in the SVG namespace
        HTMLCollection rects = root.GetElementsByTagNameNS(svgNs, "rect");

        // Iterate through the collection
        foreach (Node node in rects)
        {
            // Cast to Element to access attribute helpers
            Element rect = (Element)node;

            // Read the "id" attribute (also in the SVG namespace)
            string id = rect.GetAttributeNS(svgNs, "id");
            Console.WriteLine($"<rect> id = {id}");
        }
    }
}
