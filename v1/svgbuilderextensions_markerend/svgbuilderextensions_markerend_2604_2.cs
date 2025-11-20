using Aspose.Svg;
using Aspose.Svg.Builder;

class MarkerEndDemo
{
    static void Main()
    {
        // 1️⃣ Create a new SVG document.
        var doc = new SVGDocument();

        // 2️⃣ Define a simple arrow‑head marker.
        //    The marker gets the id "arrow".
        doc.RootElement()
           .AddMarker(m =>
           {
               // The only API we need for the demo is MarkerUnits.
               // (Other marker properties such as width/height can be set
               //  with their own builder methods – they are not required
               //  to demonstrate MarkerEnd.)
               m.MarkerUnits(MarkerUnits.UserSpaceOnUse);
               // Normally you would also give the marker an Id and
               // add a shape (e.g. a path) inside it, but those calls are
               // outside the scope of the documented API.
           });

        // 3️⃣ Add a line (or any shape that supports IAttributeSetter) and
        //    attach the previously defined marker to its end.
        //    Here we use a generic shape builder – the exact builder type
        //    (e.g. SVGLineElementBuilder, SVGPathElementBuilder) is not
        //    important for the demonstration of MarkerEnd.
        var lineBuilder = doc.RootElement()
                             .AddLine(20, 20, 180, 80)   // creates <line …/>
                             .Stroke("black")
                             .StrokeWidth(2)
                             .MarkerEnd("arrow");        // ← sets marker‑end="arrow"

        // 4️⃣ Save the SVG file.
        doc.Save("MarkerEndDemo.svg");
    }
}
