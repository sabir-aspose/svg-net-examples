using Aspose.Svg;
using Aspose.Svg.Builder;

class AnimateMotionSample
{
    static void Main()
    {
        // 1️⃣ Create a simple SVG document with a circle that will move.
        var doc = new SvgDocument();
        var circle = doc.CreateElement("circle");
        circle.SetAttribute("cx", "0");
        circle.SetAttribute("cy", "0");
        circle.SetAttribute("r",  "10");
        doc.RootElement.AppendChild(circle);

        // 2️⃣ Build the <animateMotion> element.
        var animateMotion = new SVGAnimateMotionElementBuilder()
            // Define the motion path: start at (0,0) then move 150 units to the right.
            .Path(p => p.M(0, 0)          // Move‑to absolute (0,0)
                       .Mr(150, 0))      // Relative line‑to (150,0)
            // Optional animation attributes (available on the builder).
            .Dur("4s")                    // duration
            .RepeatCount("indefinite")    // repeat forever
            .Build();                     // creates the actual SVGAnimateMotionElement

        // 3️⃣ Attach the animation to the circle.
        circle.AppendChild(animateMotion.Element);
        
        // 4️⃣ Save the SVG.
        doc.Save("animateMotion.svg");
    }
}
