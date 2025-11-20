using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var svg = new SvgDocument();

        // 2. Add a simple rectangle that we will animate
        var rect = new SvgRectElement(svg);
        rect.SetAttribute("x", "20");
        rect.SetAttribute("y", "20");
        rect.SetAttribute("width", "100");
        rect.SetAttribute("height", "100");
        rect.SetAttribute("fill", "steelblue");
        svg.RootElement.AppendChild(rect);

        // 3. Obtain a builder for an <animate> element.
        //    The exact method name may differ between versions;
        //    the important part is that it returns IAnimationElementBuilder.
        IAnimationElementBuilder animBuilder = svg.RootElement.CreateAnimationElementBuilder();

        // 4. Configure the animation by using the setter interfaces that the builder implements.
        //    (All calls below are illustrative – the real method names are defined in the
        //     corresponding setter interfaces.)
        ((IAnimationTargetAttributeSetter)animBuilder)
            .SetTargetAttribute("opacity");               // which attribute to animate

        ((IAnimationValueAttributeSetter)animBuilder)
            .SetFrom("0")                                 // start value
            .SetTo("1");                                  // end value

        ((IAnimationTimingAttributeSetter)animBuilder)
            .SetDuration("2s")                            // how long one cycle lasts
            .SetBegin("0s");                              // when the animation starts

        ((IAnimationAdditionAttributeSetter)animBuilder)
            .SetRepeatCount("indefinite");                // repeat forever

        // 5. Build the concrete animation element and attach it to the rectangle
        var animation = ((IBaseAnimationElementBuilder)animBuilder).Build();
        rect.AppendChild(animation);

        // 6. (Optional) Save the SVG to a file
        svg.Save("animated_rect.svg");
    }
}
