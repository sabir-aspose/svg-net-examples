using System;
using Aspose.Svg;
using Aspose.Svg.Filters;          // SVGFETurbulenceElement
using Aspose.Svg.DataTypes;        // SVGAnimatedLength

class Program
{
    static void Main()
    {
        // Load an SVG that contains a filter with <feTurbulence>.
        // (Replace "sample.svg" with the path to your file.)
        var document = new SVGDocument("sample.svg");

        // Find the first <filter> element (by tag name or id as needed).
        var filter = document.RootElement.GetElementsByTagName("filter")[0];

        // Inside the filter, locate the <feTurbulence> element.
        var turbulence = (SVGFETurbulenceElement)filter
                         .GetElementsByTagName("feTurbulence")[0];

        // Read the width attribute via the Width property.
        SVGAnimatedLength width = turbulence.Width;

        // Output the value (e.g., "200px", "50%").
        Console.WriteLine($"feTurbulence width = {width}");
        // Or explicitly:
        // Console.WriteLine($"feTurbulence width = {width.ToString()}");
    }
}
