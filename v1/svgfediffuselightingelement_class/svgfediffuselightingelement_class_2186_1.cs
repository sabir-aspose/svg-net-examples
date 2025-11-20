using Aspose.Svg;
using Aspose.Svg.Builder;

class DiffuseLightingDemo
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new Document();

        // 2. Build a <feDiffuseLighting> element.
        var diffuseBuilder = new SVGFEDiffuseLightingElementBuilder()
                                 .DiffuseConstant(1.2)   // strength of the lighting
                                 .SurfaceScale(2.0)      // surface height
                                 .Attribute("in", "SourceGraphic"); // input source

        // 3. Build the element inside the document.
        SVGFEDiffuseLightingElement diffuseElem = diffuseBuilder.Build(doc);

        // 4. Create a <filter> element and add the diffuse lighting primitive.
        var filter = doc.CreateElement("filter") as SVGFilterElement;
        filter.SetAttribute("id", "diffuseFilter");
        filter.AppendChild(diffuseElem);

        // 5. Add the filter to the <defs> section.
        var defs = doc.CreateElement("defs");
        defs.AppendChild(filter);
        doc.DocumentElement.AppendChild(defs);

        // 6. Apply the filter to a simple rectangle.
        var rect = doc.CreateElement("rect") as SVGRectElement;
        rect.SetAttribute("x", "10");
        rect.SetAttribute("y", "10");
        rect.SetAttribute("width", "180");
        rect.SetAttribute("height", "180");
        rect.SetAttribute("fill", "orange");
        rect.SetAttribute("filter", "url(#diffuseFilter)");
        doc.DocumentElement.AppendChild(rect);

        // 7. Save the result.
        doc.Save("DiffuseLighting.svg");
    }
}
