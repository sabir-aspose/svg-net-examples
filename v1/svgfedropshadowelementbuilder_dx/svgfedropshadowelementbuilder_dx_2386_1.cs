using System;
using Aspose.Svg;
using Aspose.Svg.Filters;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document (empty – we only need the filter part)
        var doc = new SVGDocument();

        // 2. Build a <feDropShadow> element with the default constructor
        var dropShadowBuilder = new SVGFEDropShadowElementBuilder();

        // (Optional) add a script or other configuration here
        // dropShadowBuilder.AddScript(...);

        // 3. Build the element – the builder returns an SVGFEDropShadowElement
        SVGFEDropShadowElement dropShadow = dropShadowBuilder.Build();

        // 4. The Dx property is read‑only; it reflects the current 'dx' attribute.
        //    By default the attribute is 0, but you can inspect it:
        SVGAnimatedNumber dx = dropShadow.Dx;

        Console.WriteLine($"feDropShadow dx = {dx.BaseVal}"); // prints 0
    }
}
