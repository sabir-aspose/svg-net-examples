using System;
using System.Collections.Generic;
using Aspose.Svg;
using Aspose.Svg.Dom.Events;

class WheelEventDemo
{
    static void Main()
    {
        // 1. Create a dictionary with the initial values for the event.
        //    The keys follow the SVG DOM naming convention.
        var init = new Dictionary<string, object>
        {
            // deltaZ – rotation around the Z‑axis (e.g., a vertical scroll wheel)
            { "deltaZ", 3.0 },               // positive = scroll forward
            // deltaMode – unit of the delta values (pixels, lines, pages)
            { "deltaMode", WheelEvent.DOM_DELTA_PIXEL }
        };

        // 2. Construct the wheel event. The type string is the standard DOM event name.
        var wheel = new WheelEvent("wheel", init);

        // 3. Read the values.
        Console.WriteLine($"DeltaZ   : {wheel.DeltaZ}");
        Console.WriteLine($"DeltaMode: {wheel.DeltaMode} " +
                          $"(0 = pixel, 1 = line, 2 = page)");
    }
}
