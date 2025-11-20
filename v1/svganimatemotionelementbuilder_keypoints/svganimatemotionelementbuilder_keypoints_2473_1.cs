using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new SVGDocument();

        // 2. Add a simple circle that will be animated.
        var circle = doc.CreateElement("circle");
        circle.SetAttribute("cx", "50");
        circle.SetAttribute("cy", "50");
        circle.SetAttribute("r",  "20");
        circle.SetAttribute("fill", "red");
        doc.RootElement.AppendChild(circle);

        // 3. Build an <animateMotion> element with a path and keyPoints.
        var animateMotion = new SVGAnimateMotionElementBuilder()
            .Path(p =>                     // define the motion path
            {
                // a straight line from (50,50) to (250,150)
                p.MoveTo(50, 50);
                p.LineTo(250, 150);
            })
            .KeyPoints(0.0, 0.5, 1.0)      // three key points: start, middle, end
            .Build();                     // create the concrete element

        // 4. Attach the animation to the circle.
        circle.AppendChild(animateMotion);

        // 5. Save the SVG.
        doc.Save("animateMotion_keyPoints.svg");
    }
}
