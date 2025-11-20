using System;
using Aspose.Svg;
using Aspose.Svg.Filters;

class DropShadowDemo
{
    static void Main()
    {
        // 1. Load (or create) an SVG document.
        var doc = new SVGDocument();
        var root = doc.RootElement;

        // 2. Create a <filter> element that will hold the drop‑shadow.
        var filter = doc.CreateElement("filter") as SVGFilterElement;
        filter.SetAttribute("id", "ds1");
        root.AppendChild(filter);

        // 3. Create the <feDropShadow> element.
        var dropShadow = doc.CreateElement("feDropShadow") as SVGFEDropShadowElement;
        filter.AppendChild(dropShadow);

        // 4. Set the blur radius – 4 px horizontally, 6 px vertically.
        dropShadow.SetStdDeviation(4f, 6f);

        // 5. Read back the Y component of stdDeviation.
        SVGAnimatedNumber stdDevY = dropShadow.StdDeviationY;
        // The actual numeric value is stored in stdDevY.BaseVal (not shown in the docs).
        Console.WriteLine($"stdDeviationY = {stdDevY}");
    }
}
