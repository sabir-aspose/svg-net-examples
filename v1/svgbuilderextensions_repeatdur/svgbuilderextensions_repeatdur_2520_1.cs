using System;
using Aspose.Svg;
using Aspose.Svg.Builder;          // contains the extension methods
using Aspose.Svg.Dom.Svg;          // SVG element types

class Program
{
    static void Main()
    {
        // 1️⃣ Create an empty SVG document
        var doc = new SvgDocument();

        // 2️⃣ Add a rectangle that will be animated
        var rect = doc.RootElement.AddRectangle()
                                 .Id("myRect")
                                 .X(10).Y(10)
                                 .Width(100).Height(50)
                                 .Fill("steelblue");

        // 3️⃣ Add an <animate> element that changes the rectangle's opacity
        //    (the builder for <animate> implements IAnimationTimingAttributeSetter)
        rect.AddAnimate()
            .AttributeName("opacity")               // what to animate
            .From("1").To("0")                      // values
            .Dur(TimeSpan.FromSeconds(2))           // length of one cycle
            .RepeatDur(TimeSpan.FromSeconds(8))     // total repeat time (4 cycles)
            .Begin(TimeSpan.FromSeconds(0))         // start immediately
            .Fill("freeze");                        // keep final state

        // 4️⃣ Save the SVG file
        doc.Save("repeatDur_example.svg");
    }
}
