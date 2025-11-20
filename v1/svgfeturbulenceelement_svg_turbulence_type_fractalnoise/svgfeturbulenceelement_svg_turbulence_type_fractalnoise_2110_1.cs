using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new SvgDocument();

        // 2. Build an <feTurbulence> filter that uses fractalNoise
        var turbulence = new SVGFETurbulenceElementBuilder()
            .Type(TurbulenceType.FractalNoise)               // ← use fractalNoise
            .BaseFrequency(0.05, 0.05)                       // low frequency
            .NumOctaves(4)                                   // detail level
            .Seed(42);                                       // repeatable result

        // 3. Wrap the primitive in an <filter> element
        var filter = new SVGFilterElementBuilder()
            .Id("fractalNoiseFilter")
            .Add(turbulence)
            .Build();

        // 4. Add the filter to the document’s <defs>
        doc.RootElement.AppendChild(filter);

        // 5. Create a rectangle that will be filled with the filter
        var rect = new SVGRectElementBuilder()
            .X(0).Y(0).Width(300).Height(200)
            .Fill("url(#fractalNoiseFilter)")   // apply the filter
            .Build();

        doc.RootElement.AppendChild(rect);

        // 6. Save the SVG
        doc.Save("fractalNoise.svg");
    }
}
