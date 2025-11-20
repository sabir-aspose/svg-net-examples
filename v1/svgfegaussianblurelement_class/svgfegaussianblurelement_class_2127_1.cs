using System;
using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // 1. Load (or create) an SVG document.
        var doc = new Document();                     // empty SVG document
        var root = doc.RootElement;                   // <svg> element

        // 2. Create a <filter> element that will hold the blur primitive.
        var filter = new SVGFilterElement(doc);
        filter.SetAttribute("id", "blurFilter");
        root.AppendChild(filter);

        // 3. Build the <feGaussianBlur> element.
        var blurBuilder = new SVGFEGaussianBlurElementBuilder()
                              .StdDeviation(4.0);   // dx = 4, dy = 4 (default)

        // 4. Build the concrete element and add it to the filter.
        var blur = blurBuilder.Build(doc);
        blur.In1 = new SVGAnimatedString("SourceGraphic"); // blur the original graphic
        filter.AppendChild(blur);

        // 5. Apply the filter to a simple rectangle.
        var rect = new SVGRectElement(doc);
        rect.SetAttribute("x", "10");
        rect.SetAttribute("y", "10");
        rect.SetAttribute("width", "180");
        rect.SetAttribute("height", "80");
        rect.SetAttribute("fill", "steelblue");
        rect.SetAttribute("filter", "url(#blurFilter)");
        root.AppendChild(rect);

        // 6. Save the result.
        doc.Save("blurred.svg");
    }
}
