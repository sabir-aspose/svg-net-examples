using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document.
        var doc = new SvgDocument();

        // 2. Add a rectangle (the builder returned implements ISVGElementBuilder).
        var rectBuilder = doc.RootElement()
                             .AddRect()
                             .SetX(10)
                             .SetY(10)
                             .SetWidth(80)
                             .SetHeight(40)
                             .SetFill("orange");

        // 3. Add a simple animation that moves the rectangle.
        //    The builder for the animation also implements IAnimationAdditionAttributeSetter,
        //    therefore we can call Accumulate on it.
        rectBuilder.AddAnimateTransform()
                   .SetAttributeName("transform")
                   .SetType("translate")
                   .SetFrom("0,0")
                   .SetTo("50,0")
                   .SetDur("2s")
                   .SetRepeatCount("indefinite")
                   // 4. Set the accumulate attribute – this is the call we are demonstrating.
                   .Accumulate("sum");   // possible values: "sum" or "none"

        // 5. Save the SVG file.
        doc.Save("accumulate_example.svg");
    }
}
