using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Filters;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        Document doc = new Document();

        // 2. Add a <filter> element that will contain the lighting primitives
        SVGFilterElement filter = new SVGFilterElement(doc);
        doc.RootElement.AppendChild(filter);

        // 3. Build the <fePointLight> element
        SVGFEPointLightElement pointLight = new SVGFEPointLightElementBuilder()
            .Attribute("x", "30")   // x‑coordinate of the light source
            .Attribute("y", "40")   // y‑coordinate of the light source
            .Attribute("z", "20")   // z‑coordinate (depth) of the light source
            .Build(doc);            // materialise the element in the current document

        // 4. Append the point‑light to the filter (it can later be referenced by a lighting primitive)
        filter.AppendChild(pointLight);

        // 5. Save the SVG (optional – just to see the result)
        doc.Save("pointLightExample.svg");
    }
}
