using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new SVGDocument();

        // 2. Add a simple rectangle that will be animated
        var rect = doc.RootElement.AddChild<SVGRectElementBuilder>(b =>
            b.X(20).Y(20).Width(40).Height(40).Fill("steelblue"));

        // 3. Attach an <animateMotion> element to the rectangle
        rect.AddChild<SVGAnimateMotionElementBuilder>(anim =>
            anim
                // Define the motion path (a horizontal line)
                .Path(p => p.MoveTo(0, 0).LineTo(120, 0))
                // Rotate the rectangle 45° while it moves
                .Rotate(45)                     // <-- the method we are demonstrating
                // Optional: make the animation repeat forever
                .RepeatCount("indefinite")
                .Dur("5s"));                    // animation duration

        // 4. Save the SVG file
        doc.Save("AnimatedRect.svg");
    }
}
