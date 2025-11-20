using System;
using Aspose.Svg;                 // core SVG types
using Aspose.Svg.Builder;        // builder extensions and enums

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document.
        var svgDoc = new SvgDocument();

        // 2. Build a <rect> element.
        //    SVGRectElementBuilder implements IAttributeSetter & IPresentationAttributeSetter.
        var rectBuilder = new SVGRectElementBuilder()
            .X(10)                     // set x‑position
            .Y(20)                     // set y‑position
            .Width(150)                // set width
            .Height(80)                // set height
            .Fill("steelblue")         // fill colour
            .Display(DisplayType.None); // <-- hide the rectangle

        // 3. Add the built element to the document root.
        svgDoc.RootElement.AppendChild(rectBuilder.Build());

        // 4. Save the SVG (optional – just to see the result).
        svgDoc.Save("output.svg");
        Console.WriteLine("SVG saved – the rectangle has display='none'.");
    }
}
