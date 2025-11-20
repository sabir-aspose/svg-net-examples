using Aspose.Svg;                     // core namespace
using Aspose.Svg.Builder;             // builder interfaces & extensions

// Build a tiny SVG document that contains a <rect> with a CSS class
var svgDocument = new SVGDocument();

// Start the root <svg> element
svgDocument.Root
    .AddSvg(svg =>                     // <-- SVGBuilderExtensions.AddSvg
    {
        // Set a required‑extensions attribute on the root (optional)
        svg.RequiredExtensions("http://www.w3.org/Graphics/SVG/1.1/feature#BasicStructure");

        // Add a <rect> element inside the <svg>
        svg.AddRect(rect =>            // <-- SVGSVGElementBuilder.AddRect (standard builder)
        {
            rect.X(10).Y(20)          // position
                .Width(150).Height(80)
                .Fill("orange");      // fill colour

            // Assign one or more CSS class names to the <rect>
            rect.Class("highlight", "my-rect");   // <-- SVGBuilderExtensions.Class
        });
    });

// Save the SVG to a file (or stream)
svgDocument.Save("example.svg");
