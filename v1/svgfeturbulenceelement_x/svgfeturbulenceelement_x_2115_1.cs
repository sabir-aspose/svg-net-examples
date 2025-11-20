using System;
using Aspose.Svg;
using Aspose.Svg.Filters;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document.
        var doc = new SVGDocument();

        // 2. Build a <filter> element that contains an <feTurbulence>.
        var filterBuilder = new SVGFilterElementBuilder()
            .SetId("turbFilter")
            .AddChild(
                new SVGFETurbulenceElementBuilder()
                    .SetBaseFrequency(0.04f, 0.08f)   // X = 0.04, Y = 0.08
                    .SetNumOctaves(3)
                    .SetType(SVG_TURBULENCE_TYPE_TURBULENCE) // default type
            );

        // 3. Append the filter to the document’s <defs>.
        doc.RootElement.AppendChild(filterBuilder.Build());

        // 4. Retrieve the created <feTurbulence> element.
        var turbulence = doc.GetElementsByTagName("feTurbulence")[0] as SVGFETurbulenceElement;

        // 5. Read the X component of baseFrequency.
        float baseFreqX = turbulence.BaseFrequencyX.Value; // .Value gives the float
        Console.WriteLine($"BaseFrequency X = {baseFreqX}");

        // (Optional) Save the SVG to see the filter in action.
        doc.Save("turbulence.svg");
    }
}
