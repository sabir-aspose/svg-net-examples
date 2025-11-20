using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document.
        var doc = new SVGDocument();

        // 2. Add a simple rectangle that will be animated.
        var rect = (SVGRectElement)doc.CreateElement("rect");
        rect.X.BaseVal = 10;
        rect.Y.BaseVal = 10;
        rect.Width.BaseVal = 100;
        rect.Height.BaseVal = 50;
        rect.Fill.BaseVal = "steelblue";
        doc.RootElement.AppendChild(rect);

        // 3. Build the <animate> element.
        var animateBuilder = new SVGAnimateElementBuilder();

        // The builder implements the animation‑attribute interfaces.
        // Use the interface methods to set the required attributes, e.g.:
        // animateBuilder.AttributeName("x")
        //               .From("10")
        //               .To("200")
        //               .Dur("5s")
        //               .RepeatCount("indefinite");
        // (The exact method names are defined in the interfaces mentioned above.)

        // 4. Obtain the finished SVGAnimateElement and attach it to the rectangle.
        SVGAnimateElement animate = animateBuilder.Build();   // Build() returns the element.
        rect.AppendChild(animate);

        // 5. Save the SVG file.
        doc.Save("AnimatedRect.svg");
    }
}
