using System;
using Aspose.Svg;
using Aspose.Svg.Builder;          // Builder extensions live here

class Program
{
    static void Main()
    {
        // 1️⃣ Create an empty SVG document
        var svg = new SvgDocument();

        // 2️⃣ Add a rectangle (the element we will animate)
        var rect = svg.RootElement
                     .AddChild<SvgRectElement>(r => r
                         .X(10).Y(20)               // initial position
                         .Width(80).Height(40)
                         .Fill("red"));

        // 3️⃣ Add an <animate> element that changes the rectangle's "x" attribute
        rect.AddChild<SvgAnimateElement>(a => a
            .AttributeName("x")          // which attribute to animate
            .Dur("4s")                    // duration of one cycle
            .RepeatCount("indefinite")    // repeat forever
            .Values("10", "200", "10"));  // ← the Values extension in action

        // 4️⃣ Save the SVG file (optional – just to see the result)
        svg.Save("animated-rect.svg");
    }
}
