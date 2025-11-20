using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document
        var doc = new SvgDocument();

        // 2. Add a rectangle that we will animate
        var rect = doc.CreateElement<SvgRectElement>();
        rect.SetAttribute("x", "10");
        rect.SetAttribute("y", "20");
        rect.SetAttribute("width", "120");
        rect.SetAttribute("height", "80");
        rect.SetAttribute("fill", "steelblue");
        doc.RootElement.AppendChild(rect);

        // 3. Create an animation builder (e.g., <animate> element)
        var animBuilder = doc.CreateElementBuilder<IAnimationElementBuilder>();

        // Core animation settings (target element, attribute to animate, etc.)
        animBuilder.SetTargetElement(rect);          // element that will be animated
        animBuilder.SetAttributeName("x");           // attribute to animate
        animBuilder.SetFrom("10");                   // start value
        animBuilder.SetTo("200");                    // end value
        animBuilder.SetDur("4s");                    // duration

        // 4. Obtain the additional‑attribute setter
        IAnimationAdditionAttributeSetter additionSetter =
            (IAnimationAdditionAttributeSetter)animBuilder;

        // 5. (Here you would call the extra‑attribute methods, e.g.)
        // additionSetter.SetAdditive("sum");
        // additionSetter.SetAccumulate("none");
        // The actual method names are defined by the interface but are not
        // shown in the provided documentation.

        // 6. Build the <animate> element and attach it to the rectangle
        var animateElement = animBuilder.Build();
        rect.AppendChild(animateElement);

        // 7. Save the SVG (optional)
        doc.Save("animated_rect.svg");
    }
}
