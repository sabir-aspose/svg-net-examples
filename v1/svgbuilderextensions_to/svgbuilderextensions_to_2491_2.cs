using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create a new SVG document builder
        var svgBuilder = new SVGDocumentBuilder();

        // Add an <svg> root element
        svgBuilder.AddSvg(root =>
        {
            // Example: add a <rect> element and set some core attributes
            root.AddRect(rect =>
            {
                rect.X(10)
                    .Y(20)
                    .Width(200)
                    .Height(100)
                    .Fill("orange")
                    .Class("my-rect");   // uses SVGBuilderExtensions.Class
            });

            // Example: add an <animate> element (the real 'To' method would go here)
            root.AddAnimate(anim =>
            {
                anim.AttributeName("opacity")
                    .From("0")
                    // The following line is a placeholder – replace with the real To() call
                    // .To("1")   // <-- this is the method you are asking about
                    .Dur("2s")
                    .RepeatCount("indefinite");
            });
        });

        // Save the SVG document
        svgBuilder.Build().Save("output.svg");
    }
}
