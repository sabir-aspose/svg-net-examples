using System;
using Aspose.Svg;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // 1. Load an SVG that contains an <feTurbulence> element.
        var svg = new SVGDocument("turbulence.svg");

        // 2. Find the first <feTurbulence> element.
        var turbElem = (SVGFETurbulenceElement)svg.GetElementsByTagName("feTurbulence")[0];

        // 3. Read the current 'type' attribute via the Type property.
        SVGAnimatedEnumeration typeEnum = turbElem.Type;

        // 4. Output the enumeration value (e.g. "fractalNoise" or "turbulence").
        Console.WriteLine($"Current turbulence type: {typeEnum.BaseVal}");

        // 5. (Optional) Change the type – uncomment to switch to the other mode.
        // typeEnum.BaseVal = SVG_TURBULENCE_TYPE_TURBULENCE; // constant defined on the interface
        // Console.WriteLine($"New turbulence type set to: {typeEnum.BaseVal}");
    }
}
