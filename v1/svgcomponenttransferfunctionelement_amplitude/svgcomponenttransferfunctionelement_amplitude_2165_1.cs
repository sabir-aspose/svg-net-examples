using System;
using Aspose.Svg;
using Aspose.Svg.Filters;          // contains SVGFEFuncRElement
using Aspose.Svg.Builder;          // fluent builder and Amplitude extension

class Program
{
    static void Main()
    {
        // 1. Load an existing SVG document
        var doc = new SVGDocument("input.svg");

        // 2. Locate the first <feFuncR> element (inherits SVGComponentTransferFunctionElement)
        var funcR = (SVGFEFuncRElement)doc.RootElement
                                          .GetElementsByTagName("feFuncR")[0];

        // 3. Read the current amplitude attribute
        //    SVGAnimatedNumber exposes the actual numeric value through BaseVal
        double currentAmplitude = funcR.Amplitude.BaseVal;
        Console.WriteLine($"Current amplitude: {currentAmplitude}");

        // 4. Change the amplitude using the builder extension (fluent API)
        //    The builder works on any element that implements ITransferFunctionAttributeSetter.
        var builder = new SVGBuilder();
        builder.Element("feFuncR")          // selects/creates a <feFuncR> element
               .Amplitude(2.5);            // sets amplitude="2.5"

        // 5. Save the modified SVG
        doc.Save("output.svg");
    }
}
