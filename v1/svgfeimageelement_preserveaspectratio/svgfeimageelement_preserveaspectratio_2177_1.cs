using System;
using Aspose.Svg;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // Load an SVG that contains a filter with an <feImage> element
        using (var document = new SVGDocument("filter-with-feimage.svg"))
        {
            // Find the first <feImage> element in the document
            var feImage = document.GetElementsByTagName("feImage")[0] as SVGFEImageElement;
            if (feImage == null)
            {
                Console.WriteLine("<feImage> element not found.");
                return;
            }

            // Access the PreserveAspectRatio property (read‑only)
            SVGAnimatedPreserveAspectRatio animatedRatio = feImage.PreserveAspectRatio;

            // The animated object holds a base value (the static attribute value)
            // Here we simply output its string representation.
            Console.WriteLine("preserveAspectRatio = " + animatedRatio.BaseVal);
        }
    }
}
