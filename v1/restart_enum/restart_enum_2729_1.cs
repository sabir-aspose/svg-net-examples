using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create a simple SVG document with a rectangle that will be animated.
        var doc = new SvgDocument();
        var rect = doc.CreateElement("rect");
        rect.SetAttribute("x", "10");
        rect.SetAttribute("y", "10");
        rect.SetAttribute("width", "80");
        rect.SetAttribute("height", "80");
        rect.SetAttribute("fill", "blue");
        doc.RootElement.AppendChild(rect);

        // Build an animation that changes the rectangle's fill colour.
        var animation = new AnimationBuilder()
            .SetAttributeName("fill")                 // attribute to animate
            .SetValues("blue;red;blue")               // colour sequence
            .SetDur(Dur.Media)                        // duration taken from media
            .SetRepeatCount(3)                        // repeat three times
            .SetRestart(Restart.Always)               // <-- use the Restart enum
            .Build();

        // Attach the animation to the rectangle.
        rect.AppendChild(animation);

        // Save the SVG (for demonstration – the file will contain the restart behavior).
        doc.Save("restart_example.svg");
        Console.WriteLine("SVG with Restart.Always saved.");
    }
}
