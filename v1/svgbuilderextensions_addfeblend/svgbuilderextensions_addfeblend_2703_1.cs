using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create a new SVG document using the builder
        var svgDoc = new SVGDocument();

        // Start building the root <svg> element
        svgDoc.Root
            .AddSvg(svg =>                     // <svg>
            {
                // Define a <filter> element
                svg.AddDefs(defs =>           // <defs>
                {
                    defs.AddFilter(filter => // <filter id="myFilter">
                    {
                        // Example: add a Gaussian blur primitive
                        filter.AddFeGaussianBlur(
                            stdDeviation: 3,
                            result: "blur");

                        // Add the blend primitive (actual parameters depend on the API)
                        filter.AddFeBlend(
                            // in1: "SourceGraphic",
                            // in2: "blur",
                            // mode: "multiply",
                            // result: "blended",
                            extend: blend =>        // optional further configuration
                            {
                                // If the builder exposes extra setters, use them here
                                // blend.SetSomeAttribute(...);
                            });
                    });
                });

                // Use the filter on a rectangle
                svg.AddRect(rect =>            // <rect>
                {
                    rect.X = 10;
                    rect.Y = 10;
                    rect.Width = 200;
                    rect.Height = 100;
                    rect.Fill = "red";
                    rect.Filter = "url(#myFilter)";
                });
            });

        // Save the SVG file
        svgDoc.Save("BlendExample.svg");
    }
}
