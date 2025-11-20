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

        // 2. Build a filter that contains an <feTurbulence> primitive
        var filterBuilder = new SVGFilterElementBuilder()
            .Id("turbFilter")
            .Add(
                new SVGFETurbulenceElementBuilder()
                    .BaseFrequency(0.05, 0.10)   // X = 0.05, Y = 0.10
                    .NumOctaves(2)
                    .Result("turb")
            );

        // 3. Append the filter to the <defs> section of the document
        doc.RootElement.AppendChild(filterBuilder.Build());

        // 4. Retrieve the created <feTurbulence> element
        var turbulence = (SVGFETurbulenceElement)doc
            .GetElementsByTagName("feTurbulence")[0];

        // 5. Read the Y component of baseFrequency
        SVGAnimatedNumber baseFreqY = turbulence.BaseFrequencyY;
        double yValue = baseFreqY.BaseVal;   // current (non‑animated) value

        Console.WriteLine($"BaseFrequency Y = {yValue}");
    }
}
