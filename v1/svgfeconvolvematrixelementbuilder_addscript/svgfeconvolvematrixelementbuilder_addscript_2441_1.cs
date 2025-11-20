using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create a new SVG document
        var doc = new SVGDocument();

        // Build a filter that contains a feConvolveMatrix primitive
        var filterBuilder = new SVGFilterElementBuilder()
            .Id("myFilter")
            .AddChild(
                new SVGFEConvolveMatrixElementBuilder()
                    .KernelMatrix(0, -1, 0, -1, 5, -1, 0, -1, 0)   // simple sharpening kernel
                    .TargetX(1)                                   // centre of the 3×3 kernel
                    .TargetY(1)
                    // Attach a script to the feConvolveMatrix element
                    .AddScript(script =>
                    {
                        script.Type("application/ecmascript")
                              .Content("console.log('feConvolveMatrix executed');");
                    })
            );

        // Append the filter to the <defs> section of the SVG
        doc.RootElement.AppendChild(filterBuilder.Build());

        // Use the filter on a rectangle (just to have a visible element)
        var rect = new SVGRectElementBuilder()
            .X(10).Y(10).Width(200).Height(100)
            .Fill("orange")
            .Filter("url(#myFilter)")
            .Build();

        doc.RootElement.AppendChild(rect);

        // Save the SVG
        doc.Save("ConvolveMatrixWithScript.svg");
    }
}
