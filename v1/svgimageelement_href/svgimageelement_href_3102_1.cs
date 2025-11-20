using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg;

class Program
{
    static void Main()
    {
        // Load an SVG file that contains at least one <image> element
        const string svgFile = "sample.svg";
        using (var doc = new SVGDocument(svgFile))
        {
            // Get all <image> elements in the document
            var images = doc.GetElementsByTagName("image");

            if (images.Length == 0)
            {
                Console.WriteLine("No <image> elements found.");
                return;
            }

            // Cast the first element to SVGImageElement
            var img = (SVGImageElement)images[0];

            // The Href property is an SVGAnimatedString.
            // Its BaseVal holds the actual URL string.
            string href = img.Href.BaseVal;

            Console.WriteLine($"The first <image> points to: {href}");
        }
    }
}
