using System;
using Aspose.Svg;
using Aspose.Svg.Events;

class Program
{
    static void Main()
    {
        // Load an SVG document (any simple file will do)
        var doc = new SVGDocument("sample.svg");

        // The root <svg> element is the event target for zoom events
        var svgRoot = doc.RootElement;

        // Register a handler for the "zoom" event
        svgRoot.AddEventListener("zoom", (e) =>
        {
            // Cast the generic Event to SVGZoomEvent
            var zoomEvent = (SVGZoomEvent)e;

            // NewTranslate gives the translation that will be in place after zoom
            SVGPoint newPos = zoomEvent.NewTranslate;

            // The SVGPoint exposes X and Y coordinates (read‑only)
            Console.WriteLine($"Zoom finished – new translate: X = {newPos.X}, Y = {newPos.Y}");
        });

        // Trigger a programmatic zoom (for demo purposes)
        // 2.0 = 200 % zoom, keep the current centre (0,0)
        svgRoot.Zoom(2.0f, 0.0f, 0.0f);

        // Save the result if you want to see the changed view
        doc.Save("sample_zoomed.svg");
    }
}
