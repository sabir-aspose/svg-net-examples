using Aspose.Svg;
using Aspose.Svg.Builder;          // contains SVGAnimateElementBuilder
using Aspose.Svg.Dom;              // SVG element classes

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new SVGDocument();

        // 2. Add a simple rectangle that will be animated.
        var rect = new SVGRectElement(doc);
        rect.X.BaseVal = 10;
        rect.Y.BaseVal = 10;
        rect.Width.BaseVal = 120;
        rect.Height.BaseVal = 80;
        rect.Fill.BaseVal = new SVGPaint("blue");
        doc.RootElement.AppendChild(rect);

        // 3. Build the <animate> element.
        var animateBuilder = new SVGAnimateElementBuilder();

        // The builder implements several “setter” interfaces.
        // Here you would call the appropriate methods, e.g.:
        //   animateBuilder.AttributeName("x");
        //   animateBuilder.From("10");
        //   animateBuilder.To("200");
        //   animateBuilder.Dur("5s");
        //   animateBuilder.RepeatCount("indefinite");
        // (The exact method names are defined by the interfaces mentioned above.)

        // 4. Obtain the built SVGAnimateElement.
        // (The base class provides a Build() method that returns the element.)
        SVGAnimateElement animate = animateBuilder.Build();

        // 5. Attach the animation to the rectangle.
        rect.AppendChild(animate);

        // 6. Save the SVG file (optional – just to see the result).
        doc.Save("animated_rect.svg");
    }
}
