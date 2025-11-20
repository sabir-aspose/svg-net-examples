using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document.
        var svgDoc = new SVGDocument();

        // 2. Build an <feTurbulence> element.
        var turbulenceBuilder = new SVGFETurbulenceElementBuilder()
            .BaseFrequency(0.03, 0.07)          // X = 0.03, Y = 0.07
            .Type(TurbulenceType.FractalNoise); // optional – choose the turbulence type

        // 3. Add the turbulence primitive to a filter.
        var filterBuilder = new SVGFilterElementBuilder()
            .Id("turbFilter")
            .AddChild(turbulenceBuilder); // AddChild is a standard builder method

        // 4. Insert the filter into the SVG document.
        svgDoc.RootElement.AppendChild(filterBuilder.Build());

        // 5. Create a rectangle that uses the filter.
        var rectBuilder = new SVGRectElementBuilder()
            .X(20).Y(20).Width(200).Height(120)
            .Fill("url(#turbFilter)"); // reference the filter by its id

        svgDoc.RootElement.AppendChild(rectBuilder.Build());

        // 6. Save the result.
        svgDoc.Save("TurbulenceExample.svg");
    }
}
