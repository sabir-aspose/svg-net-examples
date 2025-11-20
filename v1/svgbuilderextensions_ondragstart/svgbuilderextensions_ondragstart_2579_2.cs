using Aspose.Svg;               // Core SVG types
using Aspose.Svg.Builder;       // Builder‑extension methods

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document.
        var svgDoc = new SvgDocument();

        // 2. Attach a JavaScript handler to the root <svg> element.
        //    The handler simply writes a message to the browser console
        //    when a drag operation starts on the element.
        svgDoc.OnDragStart("console.log('drag started');");

        // 3. (Optional) Continue chaining other builder calls here,
        //    e.g. adding shapes, styles, etc.

        // 4. Save the SVG file – the document now contains the
        //    ondragstart attribute on the <svg> element.
        svgDoc.Save("drag-start-example.svg");
    }
}
