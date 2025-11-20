using System;
using Aspose.Svg;
using Aspose.Svg.Builder;          // contains IAnimationTargetElementAttributeSetter
using Aspose.Svg.Dom;               // SVG document model

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new SvgDocument();

        // 2. Add a rectangle that we will animate
        var rect = doc.CreateElement<SvgRectElement>();
        rect.X = new SvgLength(10);
        rect.Y = new SvgLength(10);
        rect.Width = new SvgLength(100);
        rect.Height = new SvgLength(50);
        rect.Fill = new SvgPaint("red");
        doc.RootElement.AppendChild(rect);

        // 3. Build an <animate> element that changes the rectangle's fill colour
        var animateBuilder = new AnimateBuilder()
            .SetAttributeName("fill")                     // attribute to animate
            .SetFrom("red")                               // start value
            .SetTo("blue")                                // end value
            .SetDur("2s")                                 // duration
            .SetRepeatCount("indefinite");                // repeat forever

        // 4. The builder implements IAnimationTargetElementAttributeSetter.
        //    We can treat it as that interface if we need a generic helper.
        IAnimationTargetElementAttributeSetter targetSetter = animateBuilder;

        // (Here you could pass 'targetSetter' to another method that only knows
        //  how to work with the target‑element attribute‑setter interface.)

        // 5. Attach the built animation to the rectangle
        rect.AppendChild(animateBuilder.Build());

        // 6. Save the SVG file
        doc.Save("animated_rect.svg");
    }
}
