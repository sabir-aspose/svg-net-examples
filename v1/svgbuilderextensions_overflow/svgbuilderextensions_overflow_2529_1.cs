using Aspose.Svg;
using Aspose.Svg.Builder;          // contains the extension methods
using Aspose.Svg.Builder.Enums;   // contains the Overflow enum

// 1. Create a new SVG document builder (any builder that implements the required interfaces)
var svgBuilder = new SVGDocumentBuilder()
    // 2. Set the overflow handling for the <svg> root element
    .Overflow(Overflow.Hidden)          // content that exceeds the viewport will be clipped
    // 3. Add a rectangle that is larger than the viewport to demonstrate the effect
    .AddRect(rect => rect
        .X(0).Y(0)
        .Width(300).Height(300)          // larger than the default 200×200 viewBox
        .Fill("red"));

// 4. Build the SVG document and save it
svgBuilder.Build().Save("overflow_hidden.svg");
