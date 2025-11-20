using System;
using Aspose.Svg;
using Aspose.Svg.Filters;

class DropShadowDemo
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new SVGDocument();

        // 2. Create a <filter> element and add it to the document.
        var filter = (SVGFilterElement)doc.CreateElement("filter");
        doc.RootElement.AppendChild(filter);

        // 3. Create an <feDropShadow> element.
        var dropShadow = (SVGFEDropShadowElement)doc.CreateElement("feDropShadow");

        // 4. Set the blur deviation (horizontal = 6, vertical = 4).
        dropShadow.SetStdDeviation(6f, 4f);

        // 5. Add the drop‑shadow element to the filter.
        filter.AppendChild(dropShadow);

        // 6. Read back the X component via StdDeviationX.
        //    The property returns an SVGAnimatedNumber; its string representation
        //    contains the current value.
        Console.WriteLine($"StdDeviationX = {dropShadow.StdDeviationX}");
        Console.WriteLine($"StdDeviationY = {dropShadow.StdDeviationY}");
    }
}
