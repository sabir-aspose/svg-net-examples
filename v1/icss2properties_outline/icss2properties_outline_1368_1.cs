using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;   // contains ICSS2Properties / ICSSStyleDeclaration

class Program
{
    static void Main()
    {
        // 1. Load an SVG document (any simple SVG will do)
        var doc = new SVGDocument("input.svg");

        // 2. Get the first <rect> element (or any element you want to style)
        var rect = doc.GetElementsByTagName("rect")[0] as SVGElement;
        if (rect == null) return;

        // 3. Obtain the element's style declaration.
        //    The Style property implements ICSSStyleDeclaration, which inherits ICSS2Properties.
        var style = rect.Style as ICSSStyleDeclaration;
        if (style == null) return;

        // 4. Set the outline using the Outline property (CSS2 shorthand)
        style.Outline = "3px dashed blue";

        // (Optional) you can also read the current value
        Console.WriteLine("Current outline: " + style.Outline);

        // 5. Save the modified SVG
        doc.Save("output.svg");
    }
}
