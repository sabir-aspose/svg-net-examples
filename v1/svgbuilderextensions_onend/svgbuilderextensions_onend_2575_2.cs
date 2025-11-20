using System;
using Aspose.Svg;
using Aspose.Svg.Builder;          // contains the extension methods

class Program
{
    static void Main()
    {
        // Create a new SVG document
        var doc = new SVGDocument();

        // Build the SVG tree using the fluent builder API
        doc.Root = new SVGBuilder()
            .AddSvg(svg =>                     // <svg>
            {
                // A simple rectangle that will be animated
                svg.AddRect(rect => rect
                    .X(10).Y(10)
                    .Width(80).Height(80)
                    .Fill("steelblue"));

                // <animate> element that fades the rectangle out
                svg.AddAnimate(anim => anim
                    .AttributeName("opacity")
                    .From("1")
                    .To("0")
                    .Dur("3s")
                    .RepeatCount("1")
                    // <-- the OnEnd call we are interested in
                    .OnEnd("console.log('Animation finished');"));
            })
            .Build();                         // finish the builder

        // Save the SVG – you can open it in a browser to see the script fire
        doc.Save("animation_with_onend.svg");
    }
}
