using System;
using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Filters;

class SpotLightDemo
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new Document();

        // 2. Build a <feSpotLight> element.
        var spotLightBuilder = new SVGFESpotLightElementBuilder()
                                   .X(0)               // light source position (x)
                                   .Y(0)               // light source position (y)
                                   .PointsAtX(0)       // point being looked at (x)
                                   .PointsAtY(0)       // point being looked at (y)
                                   .PointsAtZ(100);    // **z‑coordinate of the target point**

        // 3. Build the element and add it to a filter.
        var spotLight = spotLightBuilder.Build(doc);
        var filter = new SVGFilterElement(doc);
        filter.AppendChild(spotLight);

        // 4. Attach the filter to a simple rectangle so we can see the effect.
        var rect = new SVGRectElement(doc)
        {
            X = new SVGAnimatedLength("10"),
            Y = new SVGAnimatedLength("10"),
            Width = new SVGAnimatedLength("200"),
            Height = new SVGAnimatedLength("100"),
            Fill = new SVGAnimatedPaint("red"),
            Filter = new SVGAnimatedString(filter.Id)   // reference the filter
        };
        doc.RootElement.AppendChild(filter);
        doc.RootElement.AppendChild(rect);

        // 5. Save the SVG (or render it, etc.).
        doc.Save("SpotLightExample.svg");
    }
}
