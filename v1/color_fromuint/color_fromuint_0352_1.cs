using System;
using Aspose.Svg.Drawing;          // Color lives in this namespace
using Aspose.Svg;                  // Core SVG classes

class Program
{
    static void Main()
    {
        // 0xFF00AAFF = Alpha=255 (opaque), Red=0, Green=170, Blue=255
        uint argb = 0xFF00AAFFu;

        // Create a Color from the ARGB uint
        Color myColor = Color.FromUint(argb);

        // Show the decoded components (ToString prints RGBA values)
        Console.WriteLine("Created color: " + myColor.ToString());

        // Use the color in a simple SVG document (optional)
        var doc = new SvgDocument();
        var rect = new Aspose.Svg.Dom.Svg.SvgRectElement(doc);
        rect.Width = new Aspose.Svg.Dom.Css.SvgLength(100);
        rect.Height = new Aspose.Svg.Dom.Css.SvgLength(50);
        rect.Fill = new Aspose.Svg.Dom.Css.SvgPaint(myColor);
        doc.RootElement.AppendChild(rect);

        // Save the SVG (demonstrates that the color is applied)
        doc.Save("colored_rect.svg");
        Console.WriteLine("SVG saved as colored_rect.svg");
    }
}
