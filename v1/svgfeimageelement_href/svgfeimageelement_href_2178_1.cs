using System;
using Aspose.Svg;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // Load an SVG that contains a <feImage xlink:href="…"> element
        var doc = new SvgDocument("input.svg");

        // Find the first <feImage> element in the document
        SVGFEImageElement feImage = null;
        foreach (var node in doc.GetElementsByTagName("feImage"))
        {
            feImage = node as SVGFEImageElement;
            if (feImage != null) break;
        }

        if (feImage == null)
        {
            Console.WriteLine("No <feImage> element found.");
            return;
        }

        // The Href property is an SVGAnimatedString.
        // Its BaseVal holds the actual URL string.
        string imageUrl = feImage.Href.BaseVal;

        Console.WriteLine($"<feImage> references: {imageUrl}");
    }
}
