using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new Document();

        // 2. Build the root <svg> element
        var svg = new SVGElementBuilder()
            .SetAttribute("width", "200")
            .SetAttribute("height", "200")
            .Build(doc);

        // 3. Add a linear gradient definition
        var gradient = new SVGLinearGradientElementBuilder()
            .Id("myGrad")
            .X1("0%").Y1("0%")
            .X2("0%").Y2("100%")
            // 4. First stop – red, with a style that sets its opacity
            .AddStop(stop => stop
                .Offset("0%")
                .StopColor("red")
                .AddStyle(style => style
                    .AddRule(".stop1", rule => rule
                        .AddComment("red stop style")
                        .AddProperty("stop-opacity", "0.8"))))
            // 5. Second stop – blue, with a different style
            .AddStop(stop => stop
                .Offset("100%")
                .StopColor("blue")
                .AddStyle(style => style
                    .AddRule(".stop2", rule => rule
                        .AddProperty("stop-opacity", "0.5"))))
            .Build(doc);

        // 6. Use the gradient to fill a rectangle
        new SVGRectElementBuilder()
            .X("0").Y("0")
            .Width("200").Height("200")
            .Fill("url(#myGrad)")
            .Build(doc);

        // 7. Save the SVG
        doc.Save("gradient_with_stop_styles.svg");
    }
}
