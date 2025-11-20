using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg;

class Program
{
    static void Main()
    {
        // Load an SVG file that contains a <filter> element
        using (var document = new SVGDocument("sample.svg"))
        {
            // Find the filter element – here we assume it has id="myFilter"
            var filter = document.GetElementById("myFilter") as SVGFilterElement;
            if (filter == null)
            {
                Console.WriteLine("Filter element not found.");
                return;
            }

            // Read the xlink:href attribute via the Href property
            SVGAnimatedString hrefAnimated = filter.Href;

            // The animated string holds the actual value; ToString() returns it
            string hrefValue = hrefAnimated?.ToString() ?? "(none)";
            Console.WriteLine($"xlink:href of the filter = {hrefValue}");
        }
    }
}
