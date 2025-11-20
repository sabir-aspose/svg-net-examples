using System;
using Aspose.Svg;
using Aspose.Svg.Filters;

class DropShadowDemo
{
    static void Main()
    {
        // 1. Create a new SVG document (empty canvas)
        var doc = new SVGDocument();

        // 2. Create a <filter> element and give it an id
        var filter = doc.CreateElement("filter") as SVGFilterElement;
        filter.Id = "myDropShadow";

        // 3. Create the <feDropShadow> element
        var feDrop = new SVGFEDropShadowElement();

        // 4. Set the standard attributes
        //    – use the source alpha of the graphic as the input
        //    – offset the shadow by (4,4) user units
        //    – blur radius of 3 units in both X and Y
        feDrop.In1.BaseVal = "SourceAlpha";
        feDrop.Dx.BaseVal = 4f;
        feDrop.Dy.BaseVal = 4f;
        feDrop.SetStdDeviation(3f, 3f);

        // 5. Assemble the filter
        filter.AppendChild(feDrop);
        doc.RootElement.AppendChild(filter);

        // 6. Apply the filter to a simple rectangle (for demonstration)
        var rect = doc.CreateElement("rect") as SVGRectElement;
        rect.X.BaseVal = 20;
        rect.Y.BaseVal = 20;
        rect.Width.BaseVal = 100;
        rect.Height.BaseVal = 60;
        rect.Fill.BaseVal = "orange";
        rect.Filter.BaseVal = "url(#myDropShadow)";
        doc.RootElement.AppendChild(rect);

        // 7. Save the result
        doc.Save("DropShadowDemo.svg");
        Console.WriteLine("SVG with drop‑shadow saved.");
    }
}
