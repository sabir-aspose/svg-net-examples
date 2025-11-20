using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new Document();

        // 2. Create a <filter> element that will hold the lighting primitive.
        var filter = new SVGFilterElement(doc);
        filter.SetAttribute("id", "diffuseFilter");
        doc.RootElement.AppendChild(filter);

        // 3. Build the <feDiffuseLighting> element.
        var diffuseBuilder = new SVGFEDiffuseLightingElementBuilder()
                                 .DiffuseConstant(1.5)   // set diffuseConstant
                                 .SurfaceScale(2.0);     // set surfaceScale

        // Build the element and add it to the filter.
        SVGFEDiffuseLightingElement diffuse = diffuseBuilder.Build(doc);
        filter.AppendChild(diffuse);

        // 4. Apply the filter to a simple rectangle (just to show usage).
        var rect = new SVGRectElement(doc);
        rect.SetAttribute("x", "10");
        rect.SetAttribute("y", "10");
        rect.SetAttribute("width", "180");
        rect.SetAttribute("height", "180");
        rect.SetAttribute("fill", "orange");
        rect.SetAttribute("filter", "url(#diffuseFilter)");
        doc.RootElement.AppendChild(rect);

        // 5. Save the SVG.
        doc.Save("DiffuseLightingExample.svg");
    }
}
