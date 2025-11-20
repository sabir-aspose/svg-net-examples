using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Drawing;   // for LengthType

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var svgDoc = new SVGDocument();

        // 2. Get the root‑element builder (the <svg> element).
        var rootBuilder = svgDoc.RootElementBuilder();

        // 3. Add a <marker> element and set its reference coordinates.
        rootBuilder.AddMarker(marker =>
        {
            // Set the reference X coordinate (optional, shown for completeness).
            marker.RefX(5);                     // default unit = px

            // ---- The call we are interested in ----
            // Set the reference Y coordinate to 10 px.
            marker.RefY(10);                    // equivalent to RefY(10, LengthType.Px)

            // Define the size of the marker.
            marker.Width(20).Height(20);

            // Add a simple red square inside the marker.
            marker.AddRect(rect =>
            {
                rect.X(0).Y(0).Width(20).Height(20).Fill("red");
            });
        });

        // 4. Use the marker on a line to see the effect.
        rootBuilder.AddLine(line =>
        {
            line.X1(0).Y1(30).X2(200).Y2(30)
                .Stroke("black")
                .StrokeWidth(2)
                .MarkerEnd("url(#marker0)");   // the builder creates an id like marker0
        });

        // 5. Save the SVG file.
        svgDoc.Save("RefY_example.svg");
    }
}
