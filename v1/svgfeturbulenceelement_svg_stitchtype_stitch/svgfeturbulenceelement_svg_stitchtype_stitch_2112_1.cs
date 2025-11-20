using Aspose.Svg;
using Aspose.Svg.Filters;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document
        var doc = new SvgDocument();

        // 2. Build an <feTurbulence> element with stitching enabled
        var turbBuilder = new SVGFETurbulenceElementBuilder()
            .StitchTiles(StitchTiles.Stitch);   // <-- uses SVG_STITCHTYPE_STITCH internally

        // 3. Create a <filter> element and add the turbulence primitive
        var filter = new SvgFilterElement();
        filter.AppendChild(turbBuilder.Build());

        // 4. Attach the filter to the root (or any shape you like)
        doc.RootElement.AppendChild(filter);

        // 5. Save the SVG
        doc.Save("turbulence-stitch.svg");
    }
}
