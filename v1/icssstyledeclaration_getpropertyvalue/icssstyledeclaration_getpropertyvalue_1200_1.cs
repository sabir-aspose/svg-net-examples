using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // 1. Load an SVG file (replace with your own path)
        var document = new SVGDocument("sample.svg");

        // 2. Find the first <rect> element (any element works)
        var rect = document.GetElementsByTagName("rect")[0] as Element;
        if (rect == null) return;

        // 3. Get the computed style for that element
        IViewCSS view = document;                     // SVGDocument implements IViewCSS
        ICSSStyleDeclaration style = view.GetComputedStyle(rect);

        // 4. Retrieve individual CSS property values
        string fill   = style.GetPropertyValue("fill");          // e.g. "#ff0000"
        string stroke = style.GetPropertyValue("stroke");        // e.g. "none"
        string width  = style.GetPropertyValue("stroke-width");  // e.g. "2"

        Console.WriteLine($"fill   = {fill}");
        Console.WriteLine($"stroke = {stroke}");
        Console.WriteLine($"stroke-width = {width}");
    }
}
