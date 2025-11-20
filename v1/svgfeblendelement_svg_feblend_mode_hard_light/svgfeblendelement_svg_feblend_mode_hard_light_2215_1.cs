using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Filters;

class HardLightBlendDemo
{
    static void Main()
    {
        // 1. Create a new empty SVG document
        var doc = new SVGDocument();

        // 2. Define a simple rectangle that we will blend
        var rect = (SVGRectElement)doc.CreateElementNS(SVGNamespace.SVG, "rect");
        rect.X.BaseVal = 10;
        rect.Y.BaseVal = 10;
        rect.Width.BaseVal = 100;
        rect.Height.BaseVal = 100;
        rect.Fill.BaseVal = new SVGPaint("red");
        doc.RootElement.AppendChild(rect);

        // 3. Create a <filter> element
        var filter = (SVGFilterElement)doc.CreateElementNS(SVGNamespace.SVG, "filter");
        filter.Id = "hardLightFilter";
        doc.RootElement.AppendChild(filter);

        // 4. Add an <feBlend> element inside the filter
        var blend = (SVGFEBlendElement)doc.CreateElementNS(SVGNamespace.SVG, "feBlend");
        // The two inputs – source graphic and background – are the default values
        // 5. Set the blend mode to hard‑light
        blend.Mode.BaseVal = SVGFEBlendElement.SVG_FEBLEND_MODE_HARD_LIGHT;
        filter.AppendChild(blend);

        // 6. Apply the filter to the rectangle
        rect.Filter.BaseVal = new SVGPaint("url(#hardLightFilter)");

        // 7. Save the result
        doc.Save("hard_light_blend.svg");
        Console.WriteLine("SVG with hard‑light blend saved.");
    }
}
