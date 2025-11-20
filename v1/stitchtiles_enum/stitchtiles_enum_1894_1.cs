using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document.
        var doc = new SVGDocument();

        // 2. Build a <filter> element that contains an <feTurbulence>.
        var turbulenceBuilder = new SVGFETurbulenceElementBuilder()
                                    .Type(SVGFETurbulenceElementBuilder.TypeEnum.FractalNoise) // optional, defaults to turbulence
                                    .BaseFrequency(0.05, 0.05)                                 // optional, example values
                                    .NumOctaves(3)                                              // optional
                                    .StitchTiles(StitchTiles.Stitch);                           // <-- use the enum here

        // 3. Add the filter to the document.
        var filter = new SVGFilterElement(doc);
        filter.Id = "turbulenceFilter";
        filter.AppendChild(turbulenceBuilder.Build());

        // 4. Apply the filter to a rectangle so we can see the effect.
        var rect = new SVGRectElement(doc)
        {
            X = 0,
            Y = 0,
            Width = 200,
            Height = 200,
            Fill = new SVGPaint("url(#turbulenceFilter)")
        };
        doc.RootElement.AppendChild(filter);
        doc.RootElement.AppendChild(rect);

        // 5. Save the SVG.
        doc.Save("turbulence_stitched.svg");
    }
}
