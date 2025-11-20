using System;
using Aspose.Svg;
using Aspose.Svg.Filters;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load an existing SVG document (or create a new one)
        var doc = new SVGDocument();
        var root = doc.RootElement;

        // Create a <filter> element that will hold the primitives
        var filter = doc.CreateElement("filter") as SVGFilterElement;
        filter.SetAttribute("id", "myFilter");
        root.AppendChild(filter);

        // Create the <feImage> element
        var feImage = doc.CreateElement("feImage") as SVGFEImageElement;

        // Set the required href attribute to point to an external image
        // (the attribute name is "href" in the SVG namespace)
        feImage.SetAttribute("href", "https://example.com/image.png");

        // Optionally set other filter‑primitive attributes (e.g., x, y, width, height)
        feImage.SetAttribute("x", "0");
        feImage.SetAttribute("y", "0");
        feImage.SetAttribute("width", "100%");
        feImage.SetAttribute("height", "100%");

        // Add the <feImage> primitive to the filter
        filter.AppendChild(feImage);

        // Apply the filter to a rectangle (just for demonstration)
        var rect = doc.CreateElement("rect") as SVGRectElement;
        rect.SetAttribute("x", "10");
        rect.SetAttribute("y", "10");
        rect.SetAttribute("width", "200");
        rect.SetAttribute("height", "100");
        rect.SetAttribute("fill", "url(#myFilter)");
        root.AppendChild(rect);

        // Save the SVG
        doc.Save("output.svg");
    }
}
