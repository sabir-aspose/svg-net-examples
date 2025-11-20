using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new SvgDocument();

        // 2. Add a simple circle that will be animated.
        var circle = doc.CreateElement("circle");
        circle.SetAttribute("cx", "0");
        circle.SetAttribute("cy", "0");
        circle.SetAttribute("r", "10");
        circle.SetAttribute("fill", "red");
        doc.RootElement.AppendChild(circle);

        // 3. Build an animateMotion element that moves the circle along a line.
        var motion = new AnimateMotionBuilder()
                         .SetPath("M 0 0 L 200 0")               // motion path
                         .SetDuration(TimeSpan.FromSeconds(4))   // 4‑second animation
                         .SetRepeatCount("indefinite")           // loop forever
                         // 4. Set the rotation behavior using the Rotate enum
                         .SetRotate(Rotate.Auto);                 // ← here we use the enum

        // 5. Attach the animation to the circle.
        circle.AppendChild(motion.Build());

        // 6. Save the SVG.
        doc.Save("rotate_animation.svg");
    }
}
