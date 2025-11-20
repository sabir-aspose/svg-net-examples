using System;
using Aspose.Svg;
using Aspose.Svg.Events;

class Program
{
    static void Main()
    {
        // Load an SVG document (any simple file will do)
        var doc = new SVGDocument("sample.svg");

        // Get the root <svg> element – this is where zoom events are listened for
        var root = doc.RootElement;

        // Register a handler for the "zoom" event
        root.AddEventListener("zoom", (evt) =>
        {
            // The event object is an SVGZoomEvent
            var zoomEvt = (SVGZoomEvent)evt;

            // PreviousScale – scale that was in effect before this zoom
            float previous = zoomEvt.PreviousScale;

            // NewScale – scale that will be applied after this zoom
            float after = zoomEvt.NewScale;

            Console.WriteLine($"Zoom event: previous scale = {previous}, new scale = {after}");
        });

        // Render the SVG (or keep the document open) so that a user can actually
        // perform a zoom operation – here we just save it to prove the document is valid.
        doc.Save("output.svg");
        Console.WriteLine("Open output.svg in a viewer and zoom to see the console output.");
    }
}
