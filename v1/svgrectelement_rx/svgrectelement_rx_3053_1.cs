using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var document = new SVGDocument();

        // 2. Build a <rect> element.
        //    Width = 200px, Height = 100px, Rx = 15px (horizontal radius).
        var rectBuilder = new SVGRectElementBuilder()
                              .X(0)               // optional: X position
                              .Y(0)               // optional: Y position
                              .Width(200)         // width of the rectangle
                              .Height(100)        // height of the rectangle
                              .Rx(15);            // <-- set the 'rx' attribute

        // 3. Append the rectangle to the SVG root.
        SVGRectElement rect = (SVGRectElement)document.RootElement.AppendChild(rectBuilder.Build());

        // 4. Read the Rx value via the Rx property.
        //    The property returns an SVGAnimatedLength; its BaseVal holds the actual length.
        var rxLength = rect.Rx.BaseVal;   // BaseVal is the static (non‑animated) value
        Console.WriteLine($"Rect Rx (horizontal corner radius): {rxLength.Value}{rxLength.Unit}");

        // (Optional) Save the SVG to a file to see the result.
        document.Save("rounded_rect.svg");
    }
}
