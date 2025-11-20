using System;
using Aspose.Svg;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // Load an SVG that already contains a filter with <feDropShadow>.
        // (Replace the path with your own SVG file.)
        using (SVGDocument doc = new SVGDocument("input.svg"))
        {
            // Find the first <filter> element.
            var filter = (SVGFilterElement)doc.RootElement.GetElementsByTagName("filter")[0];

            // Find the first <feDropShadow> element inside that filter.
            var dropShadow = (SVGFEDropShadowElement)filter.GetElementsByTagName("feDropShadow")[0];

            // Read the value of the 'result' attribute.
            string resultName = dropShadow.Result.BaseVal;   // e.g. "shadowOut"

            Console.WriteLine($"The <feDropShadow> element writes its output to: {resultName}");
        }
    }
}
