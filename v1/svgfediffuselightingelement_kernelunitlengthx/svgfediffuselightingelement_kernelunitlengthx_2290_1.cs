using System;
using Aspose.Svg;
using Aspose.Svg.Filters;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new SVGDocument();

        // 2. Build a <filter> element that contains an <feDiffuseLighting> primitive
        var filterBuilder = new SVGFilterElementBuilder()
            .Id("myFilter")
            .AddChild(
                new SVGFEDiffuseLightingElementBuilder()
                    .In1("SourceGraphic")          // input image
                    .SurfaceScale(2.0)             // just an example
                    .DiffuseConstant(1.0)          // just an example
                    // 3. Set kernelUnitLength X = 4, Y = 2
                    .KernelUnitLength(dx: 4.0, dy: 2.0)
            );

        // 4. Append the filter to the document’s <defs> section
        doc.RootElement.AppendChild(filterBuilder.Build());

        // 5. Retrieve the built <feDiffuseLighting> element
        var feDiffuse = doc.GetElementsByTagName("feDiffuseLighting")[0] 
                         as SVGFEDiffuseLightingElement;

        // 6. Read the X‑component of kernelUnitLength
        SVGAnimatedNumber kernelX = feDiffuse.KernelUnitLengthX;
        Console.WriteLine($"kernelUnitLength X = {kernelX.BaseVal}");

        // (optional) Save the SVG to see the generated markup
        doc.Save("output.svg");
    }
}
