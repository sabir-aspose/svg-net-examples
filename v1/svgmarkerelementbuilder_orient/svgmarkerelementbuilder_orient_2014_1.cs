using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create a new SVG document
        var doc = new SVGDocument();

        // Build a simple arrow marker that will be attached to a line
        var markerBuilder = new SVGMarkerElementBuilder()
            .RefX(0)               // reference point X
            .RefY(5)               // reference point Y
            .MarkerWidth(10)
            .MarkerHeight(10)
            .Orient(Orient.Auto)   // <-- set orient to “auto”
            // .Orient(45)          // alternative: fixed 45° rotation
            .Path("M0,0 L0,10 L10,5 Z")   // arrow shape
            .Fill("red");

        // Add the marker definition to the <defs> section
        var defs = doc.RootElement.AppendChild(new SVGDefsElement(doc));
        defs.AppendChild(markerBuilder.Build(doc));

        // Draw a line that uses the marker at its end
        var line = new SVGLineElement(doc)
        {
            X1 = 20, Y1 = 20,
            X2 = 180, Y2 = 20,
            Stroke = "black",
            StrokeWidth = 2,
            MarkerEnd = "url(#" + markerBuilder.Id + ")"   // reference the marker
        };
        doc.RootElement.AppendChild(line);

        // Save the SVG
        doc.Save("marker-orient-example.svg");
    }
}
