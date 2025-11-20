using System;
using Aspose.Svg;                     // Core SVG classes
using Aspose.Svg.Builder;            // Builder extensions and enums

class Program
{
    static void Main()
    {
        // 1. Create a new empty SVG document
        var doc = new SvgDocument();

        // 2. Add a simple rectangle that we will animate
        var rect = doc.RootElement.AddChild<SvgRectElement>();
        rect.X = new SvgAnimatedLength(10);
        rect.Y = new SvgAnimatedLength(10);
        rect.Width  = new SvgAnimatedLength(100);
        rect.Height = new SvgAnimatedLength(100);
        rect.Fill   = new SvgAnimatedPaint("steelblue");

        // 3. Build an <animate> element for the rectangle's x‑position
        //    (the concrete builder type implements the required interfaces)
        var animateBuilder = rect.AddChild<SvgAnimateElement>()
                                 .Attribute("attributeName", "x")
                                 .From("10")
                                 .To("200")
                                 .Dur("5s")
                                 .RepeatCount("indefinite")
                                 // 4. Set the calculation mode
                                 .CalcMode(CalcMode.Linear);   // ← the extension we are demonstrating

        // 5. Save the SVG file
        doc.Save("animated_rect.svg");
    }
}
