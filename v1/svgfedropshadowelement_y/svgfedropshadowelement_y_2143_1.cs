using System;
using Aspose.Svg;
using Aspose.Svg.Filters;          // filter‑related classes
using Aspose.Svg.DataTypes;       // SVGAnimatedLength, etc.

class Program
{
    static void Main()
    {
        // 1. Load (or create) an SVG document.
        var doc = new SVGDocument();

        // 2. Create a <filter> element and add it to <defs>.
        var defs   = doc.RootElement.AppendChild<SVGDefsElement>();
        var filter = defs.AppendChild<SVGFilterElement>();
        filter.SetAttribute("id", "myDropShadow");

        // 3. Create the <feDropShadow> element.
        var dropShadow = filter.AppendChild<SVGFEDropShadowElement>();

        // 4. Set the shadow offset and blur radius.
        //    – X offset = 4, Y offset = 6 (using SetStdDeviation for blur)
        dropShadow.X.BaseVal = 4f;                 // X offset (SVGAnimatedLength)
        dropShadow.Y.BaseVal = 6f;                 // Y offset (the property we are interested in)
        dropShadow.SetStdDeviation(2f, 2f);        // stdDeviationX/Y (blur radius)

        // 5. Apply the filter to a simple rectangle so we can see the effect.
        var rect = doc.RootElement.AppendChild<SVGRectElement>();
        rect.SetAttribute("x", "20");
        rect.SetAttribute("y", "20");
        rect.SetAttribute("width", "100");
        rect.SetAttribute("height", "60");
        rect.SetAttribute("fill", "steelblue");
        rect.SetAttribute("filter", "url(#myDropShadow)");

        // 6. Output the SVG to a file (or string).
        doc.Save("DropShadowExample.svg");
        Console.WriteLine("SVG saved – Y offset of feDropShadow = " +
                          dropShadow.Y.BaseVal);
    }
}
