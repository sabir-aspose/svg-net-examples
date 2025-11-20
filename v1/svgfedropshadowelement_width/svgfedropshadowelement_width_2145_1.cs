using System;
using Aspose.Svg;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // Load an SVG document that contains a filter with <feDropShadow>
        var document = new SVGDocument("sample.svg");

        // Find the first <filter> element in the document
        var filter = document.RootElement.GetElementsByTagName("filter")[0] as SVGFilterElement;

        // Inside the filter, get the first <feDropShadow> primitive
        var dropShadow = filter.GetElementsByTagName("feDropShadow")[0] as SVGFEDropShadowElement;

        // Read the width attribute via the Width property
        SVGAnimatedLength width = dropShadow.Width;

        // Output the raw value (the SVGAnimatedLength overrides ToString())
        Console.WriteLine($"<feDropShadow> width attribute = {width}");
    }
}
