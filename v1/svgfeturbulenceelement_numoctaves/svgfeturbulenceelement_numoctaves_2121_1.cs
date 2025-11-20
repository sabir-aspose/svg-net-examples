using Aspose.Svg;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // 1. Create a new empty SVG document
        var doc = new SVGDocument();

        // 2. Build a filter that contains an <feTurbulence> element
        var turbulenceBuilder = new SVGFETurbulenceElementBuilder()
                                    .BaseFrequency(0.05)   // optional, just to see the effect
                                    .NumOctaves(4)          // <-- set the number of octaves
                                    .Seed(1);

        // 3. Create the filter element and add the turbulence primitive
        var filter = new SVGFilterElement(doc);
        filter.Id = "turbFilter";
        filter.AppendChild(turbulenceBuilder.Build(doc));

        // 4. Add the filter to the document's <defs>
        doc.RootElement.AppendChild(new SVGDefsElement(doc));
        doc.RootElement.GetElementsByTagName("defs")[0].AppendChild(filter);

        // 5. Apply the filter to a simple rectangle so we can see the result
        var rect = new SVGRectElement(doc)
        {
            X = new SVGLength(0),
            Y = new SVGLength(0),
            Width = new SVGLength(200),
            Height = new SVGLength(200),
            Fill = new SVGPaint("url(#turbFilter)")
        };
        doc.RootElement.AppendChild(rect);

        // 6. Read back the NumOctaves value from the created element
        var feTurb = (SVGFETurbulenceElement)filter.FirstChild;
        int octaves = feTurb.NumOctaves.BaseVal;   // SVGAnimatedInteger → BaseVal gives the int
        System.Console.WriteLine($"numOctaves = {octaves}");

        // 7. Save the SVG (optional)
        doc.Save("turbulence.svg");
    }
}
