using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;   // contains ICSS2Properties

class Program
{
    static void Main()
    {
        // 1. Load an existing SVG (or create a new one)
        var doc = new SvgDocument();
        var rect = doc.CreateElement("rect") as SvgRectElement;

        // 2. Set basic geometry so the rectangle is visible
        rect.X = new SvgLength(10);
        rect.Y = new SvgLength(10);
        rect.Width = new SvgLength(200);
        rect.Height = new SvgLength(100);
        rect.Fill = new SvgPaint("lightgray");

        // 3. The SVG element implements ICSS2Properties – cast to the interface
        var cssProps = (ICSS2Properties)rect;

        // 4. Assign a background image and control its repeat behaviour
        cssProps.BackgroundImage   = "url('https://example.com/pattern.png')";
        cssProps.BackgroundRepeat  = "repeat-x";   // repeat only horizontally

        // 5. Add the rectangle to the document and save
        doc.RootElement.AppendChild(rect);
        doc.Save("output.svg");
        Console.WriteLine("SVG saved with background‑repeat = repeat-x");
    }
}
