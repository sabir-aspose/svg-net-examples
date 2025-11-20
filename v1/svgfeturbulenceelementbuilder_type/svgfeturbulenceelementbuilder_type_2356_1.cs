using System;
using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new SvgDocument();

        // 2. Build a filter that contains an <feTurbulence> primitive
        var filterBuilder = new SVGFilterElementBuilder()
            .Id("myFilter")
            .AddChild(
                new SVGFETurbulenceElementBuilder()
                    // 3. Set the turbulence type (fractalNoise or turbulence)
                    .Type(SVG_TURBULENCE_TYPE.FRACTALNOISE)   // <-- the only call that maps to .Type
                    .BaseFrequency(0.05, 0.05)                // optional – set baseFrequency
                    .Result("turb")
            );

        // 4. Append the filter to the document’s <defs> section
        doc.RootElement.AppendChild(filterBuilder.Build());

        // 5. Use the filter on a simple rectangle (just to show the result)
        var rect = new SVGRectElementBuilder()
            .X(10).Y(10).Width(200).Height(100)
            .Fill("url(#myFilter)")
            .Build();

        doc.RootElement.AppendChild(rect);

        // 6. Save the SVG
        doc.Save("turbulence.svg");
    }
}
