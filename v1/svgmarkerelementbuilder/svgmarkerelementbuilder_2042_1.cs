using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var svgDoc = new SVGDocument();

        // 2. Build a simple marker (arrowhead) and add it to the root element.
        //    Only the MarkerHeight property is shown because it is the only
        //    attribute that is explicitly documented in the reference.
        svgDoc.RootElement.AddMarker(marker =>
        {
            // Set the height of the marker (in user units).
            marker.MarkerHeight = 6;          // ← confirmed property

            // (Optional) you could add inner graphics here, e.g. a <path>,
            // but those methods are not listed in the supplied context.
        });

        // 3. Add a line that will use the marker we just created.
        //    The AddLine extension method is documented, and we can
        //    reference the marker by its automatically generated id
        //    (Aspose.SVG creates ids like "marker0", "marker1", …).
        svgDoc.RootElement.AddLine(10, 20, 200, 20, line =>
        {
            // Attach the marker to the end of the line.
            // The attribute name is "marker-end" in SVG.
            line.SetAttribute("marker-end", "url(#marker0)");
        });

        // 4. Save the SVG file.
        svgDoc.Save("marker-example.svg");
    }
}
