using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Load or create an SVG document
        var doc = new SvgDocument();

        // 2. Create a simple rectangle that will be animated
        var rect = doc.CreateElement("rect");
        rect.SetAttribute("x", "10");
        rect.SetAttribute("y", "10");
        rect.SetAttribute("width", "100");
        rect.SetAttribute("height", "100");
        rect.SetAttribute("fill", "blue");
        doc.RootElement.AppendChild(rect);

        // 3. Start building an <animate> element
        IAnimationElementBuilder animateBuilder = doc.CreateElement("animate")
                                                       .AsAnimationElementBuilder();

        // 4. Cast the builder to the event‑attribute setter interface
        var eventSetter = (IAnimationEventAttributeSetter)animateBuilder;

        // 5. (Illustrative) set animation‑event attributes.
        //    The actual method names are defined in the concrete builder;
        //    here we show the intended usage pattern.
        //    e.g. eventSetter.SetOnBegin("msg('animation started')");
        //    e.g. eventSetter.SetOnEnd("msg('animation finished')");

        // 6. Finish building the animation element (example: animate opacity)
        animateBuilder
            .SetAttribute("attributeName", "opacity")
            .SetAttribute("from", "1")
            .SetAttribute("to", "0")
            .SetAttribute("dur", "2s")
            .SetAttribute("repeatCount", "indefinite");

        // 7. Append the animation to the rectangle
        rect.AppendChild(animateBuilder.Build());

        // 8. Save the SVG (optional)
        doc.Save("animation.svg");
    }
}
