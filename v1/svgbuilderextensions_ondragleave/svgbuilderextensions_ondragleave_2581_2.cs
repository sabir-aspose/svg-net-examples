using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create a new SVG document
        var svgDoc = new SvgDocument();

        // Build a <rect> element and attach a drag‑start handler
        var rectBuilder = svgDoc.RootElement()
                               .AddRect()
                               .WithX(10)
                               .WithY(20)
                               .WithWidth(150)
                               .WithHeight(100)
                               .WithFill("steelblue")
                               // Attach JavaScript that runs when dragging starts
                               .OnDragStart("handleDragStart(evt)");

        // (If OnDragLeave existed, the call would look like:)
        // .OnDragLeave("handleDragLeave(evt)");

        // Save the SVG to a file
        svgDoc.Save("drag-example.svg");
    }
}
