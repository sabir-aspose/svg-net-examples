using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create a new empty SVG document.
        var svgDoc = new SVGDocument();

        // 2. Add a rectangle that will be animated.
        var rect = svgDoc.RootElement.AddChild<SVGRectElement>();
        rect.X = new SVGLength(10);
        rect.Y = new SVGLength(10);
        rect.Width = new SVGLength(80);
        rect.Height = new SVGLength(40);
        rect.Fill = new SVGPaint("orange");

        // 3. Build an <animate> element that moves the rectangle horizontally.
        //    The builder returned by AddChild<T>() implements the required interfaces,
        //    so we can call the KeyTimes extension directly.
        var animate = svgDoc.RootElement
            .AddChild<SVGAnimateElement>()
            .SetAttribute("attributeName", "x")          // which attribute to animate
            .SetAttribute("values", "10;150;10")        // start → middle → end positions
            .SetAttribute("dur", "4s")                  // total duration
            .SetAttribute("repeatCount", "indefinite") // loop forever
            .KeyTimes(0, 0.5, 1);                       // <-- keyTimes usage

        // 4. Save the SVG file.
        svgDoc.Save("AnimatedRectangle.svg");
    }
}
