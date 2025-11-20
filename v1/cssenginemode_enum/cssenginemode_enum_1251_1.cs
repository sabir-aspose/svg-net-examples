using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // 1. Load a simple SVG document.
        var doc = new SVGDocument("sample.svg");

        // 2. Obtain the CSS engine (the property is called CssEngine in SVGDocument).
        //    The engine can be configured with a CSSEngineMode value.
        doc.CssEngine.Mode = CSSEngineMode.Default | CSSEngineMode.NotStrict;

        // 3. Access a style declaration of an element (e.g., the first <rect>).
        var rect = (SVGRectElement)doc.RootElement.GetElementsByTagName("rect")[0];
        ICSSStyleDeclaration style = rect.Style;

        // 4. Read a standard property (e.g., fill) and a non‑standard one (e.g., custom-prop).
        string fill = style.GetPropertyValue("fill");
        string custom = style.GetPropertyValue("custom-prop");   // works because NotStrict is enabled

        Console.WriteLine($"fill = {fill}");
        Console.WriteLine($"custom-prop = {custom}");
    }
}
