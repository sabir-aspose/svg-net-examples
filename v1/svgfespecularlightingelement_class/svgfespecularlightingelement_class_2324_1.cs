using Aspose.Svg;
using Aspose.Svg.Filters;
using Aspose.Svg.Builder;

class SpecularLightingDemo
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new Document();

        // 2. Build a <feSpecularLighting> element.
        var specularBuilder = new SVGFESpecularLightingElementBuilder()
            .SurfaceScale(3.0)                     // surfaceScale="3"
            .Attribute("specularConstant", "1")   // specularConstant="1"
            .Attribute("specularExponent", "20"); // specularExponent="20"

        // 3. Materialise the element inside the document.
        SVGFESpecularLightingElement specular = specularBuilder.Build(doc);

        // 4. (Optional) Add the element to a filter definition.
        var filter = new SVGFilterElement(doc);
        filter.AppendChild(specular);
        doc.RootElement.AppendChild(filter);

        // 5. Save the SVG (or render it) – here we just write to a file.
        doc.Save("specular-lighting.svg");
    }
}
