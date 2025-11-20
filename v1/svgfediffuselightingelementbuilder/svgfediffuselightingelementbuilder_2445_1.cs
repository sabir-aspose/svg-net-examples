using System;
using Aspose.Svg;
using Aspose.Svg.Saving;
using Aspose.Svg.Builder;

class DiffuseLightingDemo
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new Document();

        // 2. Create a <filter> element that will hold the lighting primitive.
        var filter = doc.CreateElement("filter");
        filter.SetAttribute("id", "diffuseFilter");
        doc.RootElement.AppendChild(filter);

        // 3. Build the <feDiffuseLighting> element.
        var diffuseBuilder = new SVGFEDiffuseLightingElementBuilder()
                                 .DiffuseConstant(1.2)      // stronger lighting
                                 .SurfaceScale(2.0)         // higher surface
                                 .KernelUnitLength(1, 1);   // square kernel

        // 4. Build the element and add it to the filter.
        var diffuseElement = diffuseBuilder.Build(doc);
        filter.AppendChild(diffuseElement);

        // 5. Apply the filter to a simple rectangle so we can see the effect.
        var rect = doc.CreateElement("rect");
        rect.SetAttribute("x", "10");
        rect.SetAttribute("y", "10");
        rect.SetAttribute("width", "180");
        rect.SetAttribute("height", "180");
        rect.SetAttribute("fill", "orange");
        rect.SetAttribute("filter", "url(#diffuseFilter)");
        doc.RootElement.AppendChild(rect);

        // 6. Save the SVG.
        doc.Save("DiffuseLighting.svg", new SvgSaveOptions(SvgFileFormat.Svg));
        Console.WriteLine("SVG with feDiffuseLighting saved.");
    }
}
