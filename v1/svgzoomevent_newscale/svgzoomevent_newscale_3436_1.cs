using System;
using Aspose.Svg;
using Aspose.Svg.Events;

class Program
{
    static void Main()
    {
        // Load an SVG document
        var doc = new SVGDocument("sample.svg");

        // Register a handler for the zoom event on the root <svg> element
        doc.RootElement.AddEventListener("zoom", (e) =>
        {
            // Cast the generic Event to SVGZoomEvent
            var zoomEvt = (SVGZoomEvent)e;

            // NewScale – the scale factor after the zoom is applied
            Console.WriteLine($"Zoom finished. New scale = {zoomEvt.NewScale}");
        });

        // (Optional) Render the document or display it in a viewer so that a zoom can occur.
        // For this minimal demo we just keep the process alive.
        Console.WriteLine("Zoom the SVG (e.g., with mouse wheel) and watch the console output.");
        Console.ReadKey();
    }
}
