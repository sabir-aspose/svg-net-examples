using System;
using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document.
        var svgDoc = new SVGDocument();

        // 2. Build an <feTurbulence> element and set its seed.
        var turbulenceBuilder = new SVGFETurbulenceElementBuilder()
                                    .Seed(0.73);          // ← the seed value

        // 3. (Optional) you can also set other attributes, e.g. baseFrequency,
        //    numOctaves, stitchTiles, etc., using the corresponding builder methods
        //    (not shown here to keep the example minimal).

        // 4. Add the built element to a <filter> and then to the SVG root.
        //    The Build() method is inherited from SVGElementBuilder<T> and returns
        //    an SVGFETurbulenceElement instance.
        var filter = new SVGFilterElement(svgDoc);
        filter.AppendChild(turbulenceBuilder.Build());   // add <feTurbulence> to <filter>

        // 5. Apply the filter to a rectangle so we can see the result.
        var rect = new SVGRectElement(svgDoc)
        {
            X = 0,
            Y = 0,
            Width = 200,
            Height = 200,
            Fill = "url(#myFilter)"                     // reference the filter
        };
        svgDoc.RootElement.AppendChild(filter);
        svgDoc.RootElement.AppendChild(rect);

        // 6. Save the SVG.
        svgDoc.Save("turbulence_seed_example.svg");
        Console.WriteLine("SVG with seeded turbulence saved.");
    }
}
