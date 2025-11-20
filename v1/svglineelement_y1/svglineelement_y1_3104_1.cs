using System;
using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Dom;

// Create an empty SVG document
using (var document = new SVGDocument())
{
    // Build a <line> element:
    //   start point (x1 = 20, y1 = 30)
    //   end   point (x2 = 180, y2 = 150)
    var lineBuilder = new SVGLineElementBuilder()
        .X1(20)                     // start‑x (method exists in the builder)
        .Y1(30)                     // start‑y  ← the API we are describing
        .X2(180)                    // end‑x
        .Y2(150);                   // end‑y

    // Create the actual SVGLineElement from the builder
    SVGLineElement line = lineBuilder.Build();

    // Append the line to the root <svg> element
    document.RootElement.AppendChild(line);

    // Optional: give the line a stroke so it is visible
    line.SetAttribute("stroke", "black");
    line.SetAttribute("stroke-width", "2");

    // Save the SVG file
    document.Save("LineWithY1.svg");
}
