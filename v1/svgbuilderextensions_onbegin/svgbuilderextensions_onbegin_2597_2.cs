using System;
using Aspose.Svg;
using Aspose.Svg.Builder;          // contains the builder classes and extensions

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var svgDoc = new SvgDocument();

        // 2. Build a simple rectangle that will be animated
        var rectBuilder = new RectangleBuilder()
            .SetX("10")
            .SetY("10")
            .SetWidth("80")
            .SetHeight("80")
            .SetFill("steelblue");

        // 3. Build an <animate> element that changes the rectangle's opacity
        var animateBuilder = new AnimateBuilder()
            .SetAttributeName("opacity")
            .SetFrom("1")
            .SetTo("0")
            .SetDur("2s")
            .SetRepeatCount("indefinite")
            // 4. Attach the script that runs when the animation starts
            .OnBegin("console.log('Animation has begun');");

        // 5. Assemble the SVG tree
        var rect = rectBuilder.Build();               // <rect …/>
        var animate = animateBuilder.Build();         // <animate … onbegin="…"/>
        rect.AddChild(animate);                       // attach animation to the rectangle
        svgDoc.RootElement.AppendChild(rect);         // add rectangle (with animation) to <svg>

        // 6. Save the SVG (optional – just to see the result)
        svgDoc.Save("AnimatedRect.svg");
    }
}
