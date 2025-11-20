using System;
using Aspose.Svg;
using Aspose.Svg.Events;

class Program
{
    static void Main()
    {
        // Load an SVG document
        var doc = new SVGDocument("sample.svg");

        // The root <svg> element is the only place where a zoom event can be listened to
        var svgRoot = doc.RootElement;               // type: SVGSVGElement (implements IEventTarget)

        // Register a handler for the "zoom" event
        svgRoot.AddEventListener("zoom", (e) =>
        {
            // Cast the generic Event to SVGZoomEvent to get zoom‑specific data
            var zoomEvt = (SVGZoomEvent)e;

            Console.WriteLine($"Zoom event fired:");
            Console.WriteLine($"  Previous scale   : {zoomEvt.PreviousScale}");
            Console.WriteLine($"  New scale        : {zoomEvt.NewScale}");
            Console.WriteLine($"  Previous translate (x,y): ({zoomEvt.PreviousTranslate.X}, {zoomEvt.PreviousTranslate.Y})");
            Console.WriteLine($"  New translate (x,y)     : ({zoomEvt.NewTranslate.X}, {zoomEvt.NewTranslate.Y})");
            Console.WriteLine($"  Zoom rectangle (screen) : X={zoomEvt.ZoomRectScreen.X}, Y={zoomEvt.ZoomRectScreen.Y}, " +
                              $"W={zoomEvt.ZoomRectScreen.Width}, H={zoomEvt.ZoomRectScreen.Height}");
        });

        // Keep the application alive so you can interact with the SVG (e.g., in a UI viewer)
        Console.WriteLine("Interact with the SVG (zoom) and press ENTER to exit.");
        Console.ReadLine();
    }
}
