using Aspose.Svg;
using Aspose.Svg.Filters;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document
        var doc = new SVGDocument();

        // 2. Build a filter that contains an feTurbulence primitive
        var turbulence = new SVGFETurbulenceElementBuilder()
                             .BaseFrequency(0.05)   // optional, default is 0.0
                             .NumOctaves(3)         // optional
                             .Seed(42.0)            // <-- set the seed
                             .Result("turb");

        var filter = new SVGFilterElementBuilder()
                         .Id("myFilter")
                         .Add(turbulence)       // add the feTurbulence primitive
                         .Build();

        // 3. Add the filter to the <defs> section
        doc.RootElement.AppendChild(filter);

        // 4. Create a rectangle that uses the filter
        var rect = new SVGRectElementBuilder()
                       .X(0).Y(0).Width(200).Height(200)
                       .Fill("url(#myFilter)")
                       .Build();

        doc.RootElement.AppendChild(rect);

        // 5. Save the SVG
        doc.Save("turbulence.svg");

        // 6. (Optional) read back the seed value
        var fe = filter.GetElementsByTagName("feTurbulence")[0] as SVGFETurbulenceElement;
        System.Console.WriteLine($"Seed written in SVG: {fe.Seed.BaseVal}");
    }
}
