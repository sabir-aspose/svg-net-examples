using System;
using Aspose.Svg;
using Aspose.Svg.Filters;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // 1. Load an SVG that contains an <feOffset> element.
        var doc = new SVGDocument("sample.svg");

        // 2. Find the first <feOffset> element in the document.
        //    (All filter primitives derive from SVGElement, so we can cast safely.)
        var feOffset = doc.GetElementsByTagName("feOffset")[0] as SVGFEOffsetElement;
        if (feOffset == null)
        {
            Console.WriteLine("<feOffset> element not found.");
            return;
        }

        // 3. Read the Width attribute via the SVGAnimatedLength object.
        //    BaseVal holds the static value; AnimatedVal would hold a runtime‑animated value.
        var widthLength = feOffset.Width;               // SVGAnimatedLength
        var widthValue  = widthLength.BaseVal.Value;    // numeric value in user units
        var widthUnit   = widthLength.BaseVal.Unit;     // e.g., UnitType.Px, UnitType.Vw, …

        // 4. Output the information.
        Console.WriteLine($"<feOffset> width = {widthValue} {widthUnit}");
    }
}
