using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new Document();

        // 2. Build a <feGaussianBlur> element with a 4‑pixel blur on both axes
        var blurBuilder = new SVGFEGaussianBlurElementBuilder()
                              .StdDeviation(dx: 4);   // dy omitted → uses the same value

        // 3. Create the <filter> element that will contain the blur primitive
        var filter = new SVGFilterElement(doc);
        filter.Id = "blurFilter";

        // 4. Add the built blur element to the filter
        filter.AppendChild(blurBuilder.Build(doc));

        // 5. Add the filter definition to the <defs> section of the SVG
        var defs = new SVGDefsElement(doc);
        defs.AppendChild(filter);
        doc.RootElement.AppendChild(defs);

        // 6. Create a rectangle that uses the filter
        var rect = new SVGRectElement(doc)
        {
            X = 10,
            Y = 10,
            Width = 200,
            Height = 100,
            Fill = new SVGPaint("red"),
            Filter = new SVGAnimatedString("url(#blurFilter)")
        };
        doc.RootElement.AppendChild(rect);

        // 7. Save the SVG
        doc.Save("blurred_rect.svg");
    }
}
