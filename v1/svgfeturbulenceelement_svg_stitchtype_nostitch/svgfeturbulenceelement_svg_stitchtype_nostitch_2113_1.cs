using Aspose.Svg;
using Aspose.Svg.Filters;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new SVGDocument();

        // 2. Build a filter that contains an feTurbulence primitive
        var filter = new SVGFilterElement(doc);
        filter.Id = "turbFilter";

        // 3. Create the feTurbulence element
        var turbulence = new SVGFETurbulenceElement(doc)
        {
            // optional: set other attributes (type, baseFrequency, etc.)
            Type = SVGFETurbulenceElement.SVG_TURBULENCE_TYPE_FRACTALNOISE,
            BaseFrequency = new SVGAnimatedNumber(0.05f)
        };

        // 4. Apply the “noStitch” mode
        //    StitchTiles is an SVGAnimatedEnumeration – its BaseVal holds the enum value.
        turbulence.StitchTiles.BaseVal = SVGFETurbulenceElement.SVG_STITCHTYPE_NOSTITCH;

        // 5. Assemble the filter
        filter.AppendChild(turbulence);
        doc.RootElement.AppendChild(filter);

        // 6. Use the filter on a simple rectangle so we can see the effect
        var rect = new SVGRectElement(doc)
        {
            X = new SVGAnimatedLength(0),
            Y = new SVGAnimatedLength(0),
            Width = new SVGAnimatedLength(200),
            Height = new SVGAnimatedLength(200),
            Fill = new SVGAnimatedPaint("lightblue"),
            Filter = new SVGAnimatedString("url(#turbFilter)")
        };
        doc.RootElement.AppendChild(rect);

        // 7. Save the SVG
        doc.Save("turbulence_noStitch.svg");
    }
}
