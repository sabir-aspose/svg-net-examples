using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Saving;

class Program
{
    static void Main()
    {
        // 1. Create a new empty SVG document.
        var doc = new SVGDocument();

        // 2. Define a marker that will be used at the mid‑points.
        //    The marker is given the id "midArrow".
        doc.RootElement.Builder()
            .AddMarker(m =>
            {
                // Set the marker’s id (required for later reference).
                m.Id("midArrow");

                // Basic marker attributes – all are confirmed in the docs.
                m.MarkerUnits(MarkerUnits.StrokeWidth);
                m.MarkerWidth(10, LengthType.Px);
                m.MarkerHeight(10, LengthType.Px);

                // (Optional) Add visual content to the marker here,
                // e.g. a small triangle or line.  This part is omitted
                // because the specific shape‑building methods are not
                // listed in the provided context.
            });

        // 3. Create a polyline and attach the previously defined marker
        //    to every mid‑point of the line.
        doc.RootElement.Builder()
            .Path("M20,20 L180,20 L180,180")   // a simple “L” shape
            .Stroke("black")
            .StrokeWidth(2)
            .MarkerMid("midArrow");            // <-- sets marker‑mid attribute

        // 4. Save the SVG file.
        doc.Save("MarkerMidExample.svg",
                 new SvgSaveOptions(SvgFileFormat.Svg));
    }
}
