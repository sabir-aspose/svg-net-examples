using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document.
        using var document = new SVGDocument();

        // 2. Build a <rect> element.
        var rectBuilder = document.RootElement
                                 .AddRectangle()
                                 .X(10).Y(10)
                                 .Width(100).Height(100)
                                 .Fill("red");

        // 3. Add an <animate> element to the rectangle and set its duration.
        rectBuilder.AddAnimate()
                   .AttributeName("opacity")          // animate the opacity attribute
                   .From("1").To("0")                // fade out
                   .Dur(TimeSpan.FromSeconds(2))    // <-- sets the ‘dur’ attribute
                   .RepeatCount("indefinite");      // loop forever

        // 4. Save the SVG.
        document.Save("rectangle-fade.svg");
    }
}
