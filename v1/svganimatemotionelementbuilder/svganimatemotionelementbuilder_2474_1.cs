using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Dom;          // for SVGDocument, SVGCircleElement, etc.

class AnimateMotionDemo
{
    static void Main()
    {
        // 1. Create a new SVG document.
        var doc = new SVGDocument();

        // 2. Add a simple circle that will be animated.
        var circle = new SVGCircleElement(doc);
        circle.SetAttribute("cx", "50");
        circle.SetAttribute("cy", "50");
        circle.SetAttribute("r",  "20");
        circle.SetAttribute("fill", "orange");
        doc.RootElement.AppendChild(circle);

        // 3. Build the <animateMotion> element.
        var animateMotion = new SVGAnimateMotionElementBuilder()
            // Define the motion path (a simple cubic‑bezier curve).
            .Path(p =>
            {
                p.MoveTo(0, 0);                     // start point (relative to the circle)
                p.CubicBezierTo(50, -50, 150, 50, 200, 0); // control points + end point
            })
            // Optional animation timing attributes (available through the
            // IAnimationTimingAttributeSetter interface).
            .Begin("0s")
            .Dur("4s")
            .RepeatCount("indefinite")
            .Build();   // creates the SVGAnimateMotionElement instance

        // 4. Attach the animation to the circle.
        circle.AppendChild(animateMotion);

        // 5. Save the SVG file.
        doc.Save("animateMotion.svg");
    }
}
