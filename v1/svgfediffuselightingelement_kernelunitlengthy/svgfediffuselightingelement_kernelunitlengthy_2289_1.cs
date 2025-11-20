using System;
using Aspose.Svg;
using Aspose.Svg.Filters;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document
        var doc = new SVGDocument();

        // 2. Build a filter that contains an feDiffuseLighting primitive
        var filterBuilder = new SVGFilterElementBuilder()
            .Id("myFilter")
            .AddChild(
                new SVGFEDiffuseLightingElementBuilder()
                    .SurfaceScale(2.0)               // just an example parameter
                    .DiffuseConstant(1.0)
                    // Set kernelUnitLength: X = 3, Y = 5
                    .KernelUnitLength(dx: 3.0, dy: 5.0)
                    .Result("diffuse")
            );

        // 3. Append the filter to the <defs> section of the document
        doc.RootElement.AppendChild(filterBuilder.Build());

        // 4. Retrieve the created feDiffuseLighting element
        var feDiffuse = doc.GetElementsByTagName("feDiffuseLighting")[0] as SVGFEDiffuseLightingElement;

        // 5. Read the Y‑component of kernelUnitLength
        SVGAnimatedNumber kernelY = feDiffuse.KernelUnitLengthY;
        Console.WriteLine($"kernelUnitLength Y = {kernelY.BaseVal.Value}");

        // (Optional) Save the SVG to verify the filter definition
        doc.Save("output.svg");
    }
}
