using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Builder.Enums;   // contains TransformationType

class Program
{
    static void Main()
    {
        // 1. Create a new empty SVG document.
        var doc = new SVGDocument();

        // 2. Add a simple rectangle that will be animated.
        var rect = doc.CreateElement("rect");
        rect.SetAttribute("x", "20");
        rect.SetAttribute("y", "20");
        rect.SetAttribute("width", "100");
        rect.SetAttribute("height", "100");
        rect.SetAttribute("fill", "orange");
        doc.Root.AppendChild(rect);

        // 3. Build an <animateTransform> element that rotates the rectangle.
        var animateBuilder = new SVGAnimateTransformElementBuilder()
                                 .Type(TransformationType.Rotate)   // set the 'type' attribute
                                 .From("0 70 70")                    // start angle (center at 70,70)
                                 .To("360 70 70")                    // end angle
                                 .Dur("5s")                          // duration
                                 .RepeatCount("indefinite");        // repeat forever

        // 4. Get the built element and attach it to the rectangle.
        SVGAnimateTransformElement animate = animateBuilder.Build();
        rect.AppendChild(animate);

        // 5. Save the SVG file.
        doc.Save("rotate-rect.svg");
    }
}
