using System;
using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Dom;

// Create a new SVG document
using (var document = new SVGDocument())
{
    // Build a <path> element
    var pathBuilder = new SVGPathElementBuilder()
        // Set the 'd' attribute – draw a triangle
        .D(pb =>
        {
            // PathBuilder provides the usual SVG path commands
            pb.MoveTo(50, 10);      // M 50 10
            pb.LineTo(90, 80);      // L 90 80
            pb.LineTo(10, 80);      // L 10 80
            pb.ClosePath();         // Z
        })
        // Optional: set a stroke so the shape is visible
        .Attribute(a => a.Stroke = "black")
        .Attribute(a => a.Fill   = "none");

    // Append the built element to the root <svg>
    document.RootElement.AppendChild(pathBuilder.Build());

    // Save the SVG file
    document.Save("triangle.svg");
}
