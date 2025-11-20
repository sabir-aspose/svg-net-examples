using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var svgDoc = new Document();

        // 2. Build an <feComposite> element.
        var feCompositeBuilder = new SVGFECompositeElementBuilder()
                                    .Operator("arithmetic")   // use arithmetic operator
                                    .K1(0.5)                  // optional – set other coefficients
                                    .K2(0.5)
                                    .K3(0.2)                  // <-- set the k3 attribute
                                    .K4(0.0);

        // 3. Add the filter primitive to a <filter> element.
        var filterBuilder = new SVGFilterElementBuilder()
                                .Id("myFilter")
                                .AddChild(feCompositeBuilder);   // Add the <feComposite>

        // 4. Attach the filter to the SVG document.
        svgDoc.RootElement.AppendChild(filterBuilder.Build());

        // 5. Apply the filter to a simple rectangle (for demonstration).
        var rect = new SVGRectElementBuilder()
                       .X(10).Y(10).Width(200).Height(100)
                       .Fill("red")
                       .Filter("url(#myFilter)");
        svgDoc.RootElement.AppendChild(rect.Build());

        // 6. Save the SVG.
        svgDoc.Save("output.svg");
    }
}
