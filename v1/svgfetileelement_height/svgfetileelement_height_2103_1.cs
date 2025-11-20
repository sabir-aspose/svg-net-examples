using System;
using Aspose.Svg;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // Load an SVG document that contains a filter definition
        var doc = new SVGDocument("input.svg");

        // Find the first <feFlood> element inside any <filter>
        var flood = doc.RootElement
                       .GetElementsByTagName("filter")[0]
                       .GetElementsByTagName("feFlood")[0] as SVGFEFloodElement;

        if (flood != null)
        {
            // Read the current height (SVGAnimatedLength)
            var currentHeight = flood.Height.BaseVal.Value;
            Console.WriteLine($"Current height: {currentHeight}");

            // Set a new height (e.g., 150 pixels)
            flood.Height.BaseVal.Value = 150;
            flood.Height.BaseVal.UnitType = SVGUnitTypes.SVG_UNIT_TYPE_USERSPACEONUSE;

            // Save the modified SVG
            doc.Save("output.svg");
        }
    }
}
