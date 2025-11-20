using System;
using Aspose.Svg;
using Aspose.Svg.Saving;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new Document();

        // 2. Build a <filter> element that will contain the lighting primitives
        var filterBuilder = new SVGFilterElementBuilder()
            .Id("myFilter")
            .X(0).Y(0).Width(200).Height(200);

        // 3. Build a <fePointLight> – set its coordinates (x, y, z)
        var pointLight = new SVGFEPointLightElementBuilder()
            .X(50)          // x‑coordinate of the light source
            .Y(30)          // <-- the method we are demonstrating
            .Z(20)          // z‑coordinate (distance from the surface)
            .Build(doc);   // creates the actual SVGFEPointLightElement

        // 4. Build a <feDiffuseLighting> primitive that uses the point light
        var diffuseLighting = new SVGFEDiffuseLightingElementBuilder()
            .DiffuseConstant(1.0)
            .In("SourceGraphic")
            .AddChild(pointLight)               // attach the point light
            .Build(doc);

        // 5. Assemble the filter
        filterBuilder.AddChild(diffuseLighting);
        var filter = filterBuilder.Build(doc);

        // 6. Append the filter to the document’s <defs> section
        var defs = new SVGDefsElementBuilder().Build(doc);
        defs.AppendChild(filter);
        doc.RootElement.AppendChild(defs);

        // 7. Apply the filter to a simple rectangle so we can see the effect
        var rect = new SVGRectElementBuilder()
            .X(10).Y(10).Width(180).Height(180)
            .Fill("orange")
            .Filter("url(#myFilter)")
            .Build(doc);
        doc.RootElement.AppendChild(rect);

        // 8. Save the SVG
        doc.Save("PointLightExample.svg", new SvgSaveOptions(SvgFileFormat.Svg));
    }
}
