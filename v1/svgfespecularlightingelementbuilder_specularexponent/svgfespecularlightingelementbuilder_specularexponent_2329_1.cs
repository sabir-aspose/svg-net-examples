using System;
using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new SVGDocument();

        // 2. Create a filter definition.
        var filter = new SVGFilterElement(doc);
        filter.Id = "specularFilter";

        // 3. Build the <feSpecularLighting> element.
        var specular = new SVGFESpecularLightingElementBuilder()
                           .SpecularConstant(1.0)      // optional, default is 1
                           .SpecularExponent(30.0)     // <-- focus of the highlight
                           .SurfaceScale(2.0)          // optional, height of the surface
                           .Build();                   // returns SVGFESpecularLightingElement

        // 4. Add the primitive to the filter.
        filter.AppendChild(specular);

        // 5. Add the filter to the document’s <defs>.
        var defs = new SVGDefsElement(doc);
        defs.AppendChild(filter);
        doc.RootElement.AppendChild(defs);

        // 6. Apply the filter to a simple rectangle.
        var rect = new SVGRectElement(doc)
        {
            X = 10, Y = 10, Width = 200, Height = 100,
            Fill = new SVGPaint("lightgray"),
            Filter = new SVGAnimatedString($"url(#{filter.Id})")
        };
        doc.RootElement.AppendChild(rect);

        // 7. Save the SVG.
        doc.Save("SpecularLighting.svg");
    }
}
