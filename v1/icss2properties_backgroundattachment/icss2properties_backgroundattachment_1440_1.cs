using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;   // contains ICSS2Properties

class Program
{
    static void Main()
    {
        // 1. Load an existing SVG (or create a new one)
        var doc = new SVGDocument("input.svg");   // replace with your file

        // 2. Get the first <rect> element (any element that implements ICSS2Properties works)
        var rect = (SvgRectElement)doc.RootElement.GetElementsByTagName("rect")[0];

        // 3. Cast the element to ICSS2Properties to access CSS2 members
        var cssProps = (ICSS2Properties)rect;

        // 4. Set background‑attachment to "fixed"
        cssProps.BackgroundAttachment = "fixed";

        // (optional) also set a background image so the effect is visible
        cssProps.BackgroundImage = "url('background.png')";
        cssProps.BackgroundRepeat = "no-repeat";

        // 5. Save the modified SVG
        doc.Save("output.svg");
        Console.WriteLine("Background‑attachment set to 'fixed' and saved to output.svg");
    }
}
