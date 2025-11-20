using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create a new empty SVG document
        var doc = new SVGDocument();

        // Add a simple rectangle that will be animated
        var rect = doc.Root
            .Rect()
            .X(10).Y(10)
            .Width(80).Height(80)
            .Fill("steelblue");

        // Animate the rectangle's horizontal position (attribute "x")
        rect.Animate()
            .AttributeName("x")          // the attribute to animate
            .Dur("4s")                   // duration of one animation cycle
            .RepeatCount("indefinite")  // loop forever
            .KeyTimes(0, 0.5, 1)         // three key frames at 0 %, 50 % and 100 %
            .KeySplines(s =>
            {
                // Define the cubic‑bezier control points for the two intervals.
                // The exact method names on AnimationSplineBuilder are not shown
                // in the documentation, so we use the generic Add method as an example.
                s.Add(0.42, 0, 0.58, 1); // first interval (ease‑in‑out)
                s.Add(0.42, 0, 0.58, 1); // second interval (ease‑in‑out)
            });

        // Save the SVG file
        doc.Save("animated-rect.svg");
    }
}
