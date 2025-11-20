using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg;   // contains SVGPatternElement

class Program
{
    static void Main()
    {
        // Load an existing SVG that contains a <pattern id="myPattern" y="20">
        using (var doc = new SVGDocument("input.svg"))
        {
            // Find the pattern element by its id
            SVGPatternElement pattern = (SVGPatternElement)doc.GetElementById("myPattern");

            // Access the Y attribute via the Y property
            SVGAnimatedLength yAnimated = pattern.Y;

            // The underlying length value is stored in BaseVal (the static value)
            // (BaseVal is part of SVGAnimatedLength in the Aspose.SVG API)
            var yLength = yAnimated.BaseVal;

            Console.WriteLine($"Pattern Y = {yLength.Value} {yLength.UnitType}");
        }
    }
}
