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

        // 2. Build a <filter> element that contains an <feTurbulence> primitive
        var filter = new SVGFilterElement(doc);
        doc.RootElement.AppendChild(filter);

        // 3. Use the builder to create the feTurbulence element and set its base frequencies
        var turbulence = new SVGFETurbulenceElementBuilder()
                            .BaseFrequency(0.05, 0.08)   // X = 0.05, Y = 0.08
                            .NumOctaves(3)               // optional – just to make the filter visible
                            .Build(doc);                 // returns an SVGFETurbulenceElement

        filter.AppendChild(turbulence);

        // 4. Read the X component of the baseFrequency attribute
        SVGAnimatedNumber baseFreqX = turbulence.BaseFrequencyX;
        Console.WriteLine($"BaseFrequency X = {baseFreqX.BaseVal}");

        // (Optional) Save the SVG to see the filter in action
        doc.Save("turbulence.svg");
    }
}
