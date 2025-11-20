using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;   // ICSS2Properties lives here

class Program
{
    static void Main()
    {
        // 1. Load an SVG document (or create a new one)
        var doc = new SvgDocument();
        var root = doc.RootElement;               // <svg> element

        // 2. Add a simple rectangle that we will move with the "left" property
        var rect = new SvgRectElement(doc)
        {
            Width  = "100",
            Height = "50",
            Fill   = "steelblue"
        };
        root.AppendChild(rect);

        // 3. The Style object of the rectangle implements ICSS2Properties.
        //    Set the CSS2 "left" property to shift the rectangle 40 px from the left edge.
        ICSS2Properties style = rect.Style;
        style.Left = "40px";

        // 4. Save the result so you can see the effect
        doc.Save("output.svg");
        Console.WriteLine("SVG saved – rectangle positioned with left = 40px");
    }
}
