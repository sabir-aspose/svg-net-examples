using System;
using Aspose.Svg;
using Aspose.Svg.Events;

class Program
{
    static void Main()
    {
        // Load an SVG file (any simple SVG will do)
        var doc = new SVGDocument("sample.svg");

        // The root <svg> element is the only place where zoom events are recognised
        var root = doc.RootElement;               // type: SVGSVGElement

        // Register a handler for the "zoom" event
        root.AddEventListener("zoom", (e) =>
        {
            // Cast the generic Event to SVGZoomEvent
            var zoomEvent = (SVGZoomEvent)e;

            // Get the zoom rectangle in screen units
            SVGRect rect = zoomEvent.ZoomRectScreen;

            // Output its coordinates and size
            Console.WriteLine(
                $"Zoom rectangle – X:{rect.X}, Y:{rect.Y}, " +
                $"Width:{rect.Width}, Height:{rect.Height}");
        });

        // Keep the console alive while you interact with the SVG (e.g., in a UI)
        Console.WriteLine("Zoom the SVG (mouse wheel, pinch, etc.) and watch the output.");
        Console.ReadLine();
    }
}
