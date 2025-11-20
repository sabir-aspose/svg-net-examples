using System;
using Aspose.Svg;                 // Core SVG types
using Aspose.Svg.Dom;            // SVGDocument, SVGImageElement
using Aspose.Svg.Dom.Svg;        // SVGAnimatedLength

class Program
{
    static void Main()
    {
        // 1. Load an existing SVG that contains an <image> element.
        //    (Assume "sample.svg" has: <image href="logo.png" x="30" y="80" …/>)
        var doc = new SVGDocument("sample.svg");

        // 2. Find the first <image> element in the document.
        //    The DOM API returns it as SVGImageElement.
        var image = (SVGImageElement)doc.GetElementsByTagName("image")[0];

        // 3. Access the Y property – it is an SVGAnimatedLength.
        SVGAnimatedLength yLength = image.Y;

        // 4. The base (static) value of the length is stored in BaseVal.
        //    BaseVal.Value gives the numeric part, BaseVal.UnitType tells the unit.
        float yValue = yLength.BaseVal.Value;
        ushort yUnit  = yLength.BaseVal.UnitType;   // e.g. SVGLengthType.Number, Percent, etc.

        // 5. Show the result.
        Console.WriteLine($"Image Y = {yValue} (unit type = {yUnit})");
    }
}
