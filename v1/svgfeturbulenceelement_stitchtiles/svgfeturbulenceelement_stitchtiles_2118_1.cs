using System;
using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // 1. Create a new empty SVG document.
        var doc = new SVGDocument();

        // 2. Build an <feTurbulence> element.
        //    Here we choose the "stitch" mode so that the generated noise tiles seamlessly.
        var turbulenceBuilder = new SVGFETurbulenceElementBuilder()
                                    .StitchTiles(StitchTiles.Stitch);   // <-- set stitchTiles

        // 3. Build the element.
        SVGFETurbulenceElement turbulence = turbulenceBuilder.Build();

        // 4. (Optional) read back the value that was set.
        ushort stitchValue = turbulence.StitchTiles.BaseVal;   // 0 = noStitch, 1 = stitch
        Console.WriteLine($"stitchTiles = {(stitchValue == SVGFETurbulenceElement.SVG_STITCHTYPE_STITCH ? "stitch" : "noStitch")}");

        // 5. Add the element to the document (e.g., inside a <filter>).
        var filter = doc.CreateFilter("myFilter", 200, 200);
        filter.AppendChild(turbulence);
        doc.RootElement.AppendChild(filter);

        // 6. Save the SVG so you can see the effect.
        doc.Save("turbulence_stitch.svg");
    }
}
