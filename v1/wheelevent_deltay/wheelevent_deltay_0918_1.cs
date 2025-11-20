using System;
using System.Collections.Generic;
using Aspose.Svg;
using Aspose.Svg.Dom.Events;

class Program
{
    static void Main()
    {
        // 1. Create a simple SVG document (just to have a DOM to work with)
        var svgDoc = new SVGDocument();
        var root = svgDoc.RootElement;

        // 2. Attach a wheel‑event handler to the root element
        root.AddEventListener("wheel", ev =>
        {
            // Cast the generic Event to WheelEvent
            var wheel = ev as WheelEvent;
            if (wheel != null)
            {
                Console.WriteLine($"DeltaY = {wheel.DeltaY}");
                Console.WriteLine($"DeltaMode = {wheel.DeltaMode} (0 = pixel, 1 = line, 2 = page)");
            }
        });

        // 3. Simulate a wheel event – normally the browser would fire this.
        //    Here we create it manually and dispatch it.
        var init = new Dictionary<string, object>
        {
            // Example values: 120 pixels forward, pixel units
            { "deltaY", 120.0 },
            { "deltaMode", WheelEvent.DOM_DELTA_PIXEL }
        };

        var wheelEvent = new WheelEvent("wheel", init);
        root.DispatchEvent(wheelEvent);
    }
}
