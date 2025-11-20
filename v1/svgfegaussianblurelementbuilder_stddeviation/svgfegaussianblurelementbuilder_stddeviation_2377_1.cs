using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new SVGDocument();

        // 2. Build a <feGaussianBlur> element with a 4‑pixel blur
        //    on the X‑axis and 2‑pixel blur on the Y‑axis.
        var blurBuilder = new SVGFEGaussianBlurElementBuilder()
                              .StdDeviation(dx: 4.0, dy: 2.0);

        // 3. Create a <filter> element and attach the blur primitive.
        var filter = doc.CreateElement("filter") as SVGFilterElement;
        filter.Id = "myBlur";
        filter.AppendChild(blurBuilder.Build());   // Build() creates the actual element

        // 4. Add the filter to the SVG <defs> section.
        var defs = doc.CreateElement("defs") as SVGDefsElement;
        defs.AppendChild(filter);
        doc.RootElement.AppendChild(defs);

        // 5. Apply the filter to a rectangle so we can see the effect.
        var rect = doc.CreateElement("rect") as SVGRectElement;
        rect.X = new SVGAnimatedLength(10);
        rect.Y = new SVGAnimatedLength(10);
        rect.Width = new SVGAnimatedLength(200);
        rect.Height = new SVGAnimatedLength(100);
        rect.Fill = new SVGAnimatedPaint("steelblue");
        rect.SetAttribute("filter", "url(#myBlur)");
        doc.RootElement.AppendChild(rect);

        // 6. Save the SVG file
        doc.Save("blurred_rect.svg");
        Console.WriteLine("SVG with Gaussian blur saved.");
    }
}
