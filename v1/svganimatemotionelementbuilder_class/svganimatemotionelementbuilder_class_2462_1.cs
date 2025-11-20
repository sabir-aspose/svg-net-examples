using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create a new empty SVG document
        var doc = new SVGDocument();

        // 2. Add a simple circle that will be animated
        var circle = doc.CreateElement("circle");
        circle.SetAttribute("cx", "20");
        circle.SetAttribute("cy", "20");
        circle.SetAttribute("r",  "10");
        circle.SetAttribute("fill", "red");
        doc.RootElement.AppendChild(circle);

        // 3. Build the <animateMotion> element
        var animateMotion = new SVGAnimateMotionElementBuilder()
            .Path(p =>                     // define the motion path
            {
                // Move to (20,20) then draw a line to (180,20) and back
                p.MoveTo(20, 20);
                p.LineTo(180, 20);
                p.LineTo(20, 20);
            })
            // optional animation attributes (available on the builder)
            .Begin("0s")
            .Dur("5s")
            .RepeatCount("indefinite")
            .Build();                    // creates the SVGAnimateMotionElement

        // 4. Attach the animation to the circle
        circle.AppendChild(animateMotion);

        // 5. Save the SVG file
        doc.Save("animateMotion.svg");
    }
}
