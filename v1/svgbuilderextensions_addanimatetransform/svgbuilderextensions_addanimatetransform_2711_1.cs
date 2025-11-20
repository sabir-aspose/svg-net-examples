using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document
        var doc = new SvgDocument();

        // 2. Build the root <svg> element
        doc.RootElementBuilder()
            // 3. Add a rectangle that will be animated
            .AddRect(rect => rect
                .X(20).Y(20).Width(120).Height(80).Fill("orange")
                // 4. Attach an <animateTransform> to the rectangle
                .AddAnimateTransform(anim => 
                {
                    // The concrete attribute‑setting methods are defined on
                    // SVGAnimateTransformElementBuilder (e.g. Type, From, To, Dur,
                    // RepeatCount). They are not listed in the supplied docs, so
                    // they are shown here as comments.
                    // anim.Type("rotate");
                    // anim.From("0 80 60");
                    // anim.To("360 80 60");
                    // anim.Dur("4s");
                    // anim.RepeatCount("indefinite");
                })
            );

        // 5. Save the SVG file
        doc.Save("animated-rect.svg");
    }
}
