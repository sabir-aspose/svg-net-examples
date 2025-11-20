using Aspose.Svg;
using Aspose.Svg.Filters;
using Aspose.Svg.Builder;

class SpecularLightingDemo
{
    static void Main()
    {
        // 1. Load a simple SVG (or create a new one)
        var doc = new SVGDocument();
        var rect = doc.CreateElement("rect");
        rect.SetAttribute("x", "10");
        rect.SetAttribute("y", "10");
        rect.SetAttribute("width", "180");
        rect.SetAttribute("height", "180");
        rect.SetAttribute("fill", "steelblue");
        doc.RootElement.AppendChild(rect);

        // 2. Build a filter that contains <feSpecularLighting>
        var filter = new SVGFilterElementBuilder()
            .Result("specularResult")
            .AppendChild(
                new SVGFESpecularLightingElementBuilder()
                    .SurfaceScale(2.0)          // surfaceScale attribute
                    .SpecularConstant(1.0)      // specularConstant attribute
                    .SpecularExponent(20.0)     // specularExponent attribute
                    .LightSource(new SVGPointLightElementBuilder()
                                    .X(0).Y(0).Z(200)) // simple point light
                    .Build())
            .Build();

        // 3. Add the filter to the document and reference it from the rectangle
        doc.RootElement.AppendChild(filter);
        rect.SetAttribute("filter", $"url(#{filter.Id})");

        // 4. Save the result
        doc.Save("SpecularLighting.svg");
    }
}
