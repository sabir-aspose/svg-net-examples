using System;
using Aspose.Svg;
using Aspose.Svg.Filters;          // contains SVGFEConvolveMatrixElement
using Aspose.Svg.Dom;              // base DOM classes

class Program
{
    static void Main()
    {
        // 1. Load an SVG that contains a <filter> with <feConvolveMatrix>.
        var document = new SVGDocument("sample.svg");

        // 2. Find the first <feConvolveMatrix> element.
        //    (You can also use XPath or other DOM queries.)
        var convolve = document.GetElementsByTagName("feConvolveMatrix")[0]
                               as SVGFEConvolveMatrixElement;

        if (convolve == null)
        {
            Console.WriteLine("No <feConvolveMatrix> element found.");
            return;
        }

        // 3. Read the Width property (SVGAnimatedLength).
        SVGAnimatedLength animatedWidth = convolve.Width;

        // 4. The base (static) length value is stored in BaseVal.
        //    (SVGAnimatedLength follows the SVG DOM spec – BaseVal is an SVGLength.)
        var baseLength = animatedWidth.BaseVal;

        // 5. Output the width value and its unit type.
        Console.WriteLine($"Filter width = {baseLength.Value} {baseLength.UnitType}");
        // UnitType is an enum from SVGUnitTypes (e.g., SVG_UNIT_TYPE_USERSPACEONUSE).

        // 6. (Optional) If the width is animated, the AnimVal property gives the current animated value.
        // var currentLength = animatedWidth.AnimVal;
    }
}
