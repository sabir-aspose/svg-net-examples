using Aspose.Svg;
using Aspose.Svg.Builder;

class PaintOrderDemo
{
    static void Main()
    {
        // Create a new SVG document
        var doc = new SvgDocument();

        // Build a <rect> element using the fluent builder
        var rectBuilder = doc.RootElement()
                             .AddChild("rect")          // create <rect>
                             .Builder()                 // get its builder
                             .X(10).Y(20)               // position
                             .Width(150).Height(80)     // size
                             .Fill("orange")            // fill colour
                             .Stroke("black")           // stroke colour
                             // Set paint-order: fill first, then stroke, then markers
                             .PaintOrder(PaintOrder.FillStrokeMarkers);

        // Append the built element to the document (the builder already did this)
        // Save the SVG file
        doc.Save("paint-order-example.svg");
    }
}
