using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var svg = new SvgDocument();

        // 2. Add a simple rectangle that will be animated.
        var rect = svg.RootElement.AddRect()
                                 .X(10).Y(10)
                                 .Width(100).Height(100)
                                 .Fill("red");

        // 3. Add an <animate> element that changes the rectangle's opacity.
        //    The builder returned by AddAnimation implements IAnimationTimingAttributeSetter.
        var animBuilder = rect.AddAnimation("animate")
                              .AttributeName("opacity")
                              .From("1")
                              .To("0")
                              .Values("1;0")
                              .KeyTimes("0;1")
                              .CalcMode("linear");

        // 4. Cast the builder to the timing‑setter interface and set timing attributes.
        IAnimationTimingAttributeSetter timing = (IAnimationTimingAttributeSetter)animBuilder;

        // The concrete members are not listed in the supplied documentation,
        // but typical timing attributes are `Begin`, `Dur`, `RepeatCount`, etc.
        // Uncomment and adjust the lines below according to the actual API version you use:
        // timing.Begin = "0s";          // start immediately
        // timing.Dur   = "3s";          // run for 3 seconds
        // timing.RepeatCount = "indefinite"; // repeat forever

        // 5. Save the SVG file.
        svg.Save("animation.svg");
    }
}
