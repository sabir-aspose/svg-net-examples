using System;
using Aspose.Svg;
using Aspose.Svg.Builder;          // builder API
using Aspose.Svg.Dom.Svg;          // SVG DOM classes

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new SVGDocument();

        // 2. Add a rectangle that we will animate
        var rect = new SVGRectElement(doc)
        {
            X = 20,
            Y = 20,
            Width = 150,
            Height = 80,
            Fill = new SVGPaint("steelblue")
        };
        doc.Root.AppendChild(rect);

        // 3. Build an <animate> element that changes the rectangle's opacity
        var animateBuilder = new SvgElementBuilder<SVGAnimateElement>(doc);

        animateBuilder
            // attribute to animate
            .Attribute("attributeName", "opacity")
            // start and end values
            .From(1.0)                     // 1 = fully opaque
            .To(0.0)                       // 0 = fully transparent
            // duration of one cycle (2 seconds)
            .Dur(TimeSpan.FromSeconds(2))
            // 4. Set the maximum allowed duration of the animation to 5 seconds
            .Max(TimeSpan.FromSeconds(5));

        // 5. Attach the built <animate> element to the rectangle
        rect.AppendChild(animateBuilder.Build());

        // 6. Save the SVG file
        doc.Save("AnimatedRect.svg");
    }
}
