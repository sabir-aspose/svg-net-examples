using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new SVGDocument();

        // 2. Build a <filter> element that contains <feDiffuseLighting>.
        var filterBuilder = new SVGFilterElementBuilder()
            .Id("diffuseFilter")                                   // give the filter an id
            .AddChild(                                              // add the lighting primitive
                new SVGFEDiffuseLightingElementBuilder()
                    .In1("SourceGraphic")                         // input image
                    .SurfaceScale(2.0)                            // how far the surface is displaced
                    .DiffuseConstant(1.0)                         // intensity of the diffuse lighting
                    .KernelUnitLength(0.5, 0.5)                    // <-- the call we are demonstrating
                    .Result("lit")                                // name of the output of this primitive
            );

        // 3. Append the filter to the SVG root.
        doc.RootElement.AppendChild(filterBuilder.Build());

        // 4. Apply the filter to a simple rectangle (optional, just to see the effect).
        var rect = new SVGRectElementBuilder()
            .X(10).Y(10).Width(200).Height(100)
            .Fill("orange")
            .Filter("url(#diffuseFilter)");
        doc.RootElement.AppendChild(rect.Build());

        // 5. Save the SVG.
        doc.Save("DiffuseLightingWithKernelUnitLength.svg");
    }
}
