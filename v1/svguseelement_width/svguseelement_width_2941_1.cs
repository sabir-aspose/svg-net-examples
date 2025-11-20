using System;
using Aspose.Svg;
using Aspose.Svg.Dom;          // DOM classes (SVGDocument, SVGUseElement, …)

class Program
{
    static void Main()
    {
        // 1. Load an SVG that contains a <use> element.
        using (var doc = new SVGDocument("sample.svg"))
        {
            // 2. Find the first <use> element in the document.
            var useNode = (SVGUseElement)doc.GetElementsByTagName("use")[0];

            // 3. Get the animated length object that represents the 'width' attribute.
            SVGAnimatedLength animatedWidth = useNode.Width;

            // 4. Read the static (base) length value.
            //    (SVGAnimatedLength exposes a BaseVal property that holds an SVGLength.)
            var baseLength = animatedWidth.BaseVal;

            // 5. Output the numeric value and its unit type.
            Console.WriteLine($"<use> width = {baseLength.Value} {baseLength.UnitType}");
        }
    }
}
