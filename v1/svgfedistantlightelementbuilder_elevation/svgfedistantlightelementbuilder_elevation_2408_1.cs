using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document (empty)
        var svgDoc = new SVGDocument();

        // 2. Build a <feDistantLight> element and set its elevation to 45°
        var distantLightBuilder = new SVGFEDistantLightElementBuilder()
                                      .Elevation(45);   // elevation in degrees

        // 3. (Optional) Add the built element to a filter – this part depends on
        //    the rest of your filter‑building code. The builder itself already
        //    contains the correct elevation attribute.

        // 4. Save the SVG (the document currently has no visual content,
        //    but the builder shows how to set the attribute)
        svgDoc.Save("output.svg");
    }
}
