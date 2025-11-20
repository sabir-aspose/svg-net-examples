using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Dom;

// 1. Create a new SVG document.
var doc = new SVGDocument();

// 2. Build a linear gradient that will be referenced later.
var gradientBuilder = new SVGLinearGradientElementBuilder()
    .SetId("myGrad");                     // set an id for the gradient (core attribute)

// 3. First colour stop – red at the start of the gradient.
gradientBuilder.AddStop(stop =>
{
    // The builder passed to the lambda is an SVGStopElementBuilder.
    stop.SetAttribute("offset", "0%");          // position
    stop.SetAttribute("stop-color", "red");    // colour
});

// 4. Second colour stop – blue at the end of the gradient.
gradientBuilder.AddStop(stop =>
{
    stop.SetAttribute("offset", "100%");
    stop.SetAttribute("stop-color", "blue");
});

// 5. Finish the gradient and attach it to the document.
SVGLinearGradientElement gradient = gradientBuilder.Build();
doc.RootElement.AppendChild(gradient);

// 6. Use the gradient on a simple rectangle.
var rectBuilder = new SVGRectElementBuilder()
    .SetAttribute("x", "10")
    .SetAttribute("y", "10")
    .SetAttribute("width", "180")
    .SetAttribute("height", "180")
    .SetAttribute("fill", "url(#myGrad)");   // reference the gradient
doc.RootElement.AppendChild(rectBuilder.Build());

// 7. Save the SVG file.
doc.Save("gradient_example.svg");
