using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg;

class Program
{
    static void Main()
    {
        // 1. Load an SVG that contains a filter with <feDiffuseLighting>
        var doc = new SVGDocument("filter-demo.svg");

        // 2. Find the first <feDiffuseLighting> element in the document
        //    (any DOM‑search method works – here we use GetElementsByTagName)
        var diffuseElems = doc.GetElementsByTagName("feDiffuseLighting");
        if (diffuseElems.Length == 0)
        {
            Console.WriteLine("No <feDiffuseLighting> element found.");
            return;
        }

        var diffuse = (SVGFEDiffuseLightingElement)diffuseElems[0];

        // 3. Read the Height property (SVGAnimatedLength)
        SVGAnimatedLength heightAnim = diffuse.Height;

        // 4. The base value holds the actual length value
        SVGLength baseHeight = heightAnim.BaseVal;

        // 5. Output the height value and its unit type
        Console.WriteLine($"Height = {baseHeight.Value} {baseHeight.UnitType}");
        // UnitType is one of the constants from SVGUnitTypes (e.g., SVG_UNIT_TYPE_USERSPACEONUSE)
    }
}
