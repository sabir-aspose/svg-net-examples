using System;
using Aspose.Svg;
using Aspose.Svg.Dom;          // for SVGDocument, SVGPatternElement
using Aspose.Svg.Dom.Svg;      // for SVGAnimatedRect

class Program
{
    static void Main()
    {
        // 1. Load an SVG file that contains a <pattern> element
        var doc = new SVGDocument("pattern-example.svg");

        // 2. Find the first <pattern> element
        var pattern = (SVGPatternElement)doc.GetElementsByTagName("pattern")[0];

        // 3. Access its ViewBox (read‑only)
        SVGAnimatedRect viewBox = pattern.ViewBox;

        // 4. The animated rect has a BaseVal (the actual rectangle)
        var rect = viewBox.BaseVal;

        Console.WriteLine($"Pattern viewBox: minX={rect.X}, minY={rect.Y}, " +
                          $"width={rect.Width}, height={rect.Height}");
    }
}
