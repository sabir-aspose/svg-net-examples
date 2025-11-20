using System;
using System.Collections.Generic;
using Aspose.Svg;
using Aspose.Svg.Dom.Events;

class WheelEventDemo
{
    static void Main()
    {
        // Create a WheelEvent – the init dictionary can contain any
        // standard event fields; here we only need the type.
        var wheel = new WheelEvent("wheel", new Dictionary<string, object>());

        // Inspect the delta mode.
        if (wheel.DeltaMode == WheelEvent.DOM_DELTA_PAGE)
        {
            Console.WriteLine("Delta values are expressed in pages.");
            Console.WriteLine($"DeltaX = {wheel.DeltaX} pages");
            Console.WriteLine($"DeltaY = {wheel.DeltaY} pages");
            Console.WriteLine($"DeltaZ = {wheel.DeltaZ} pages");
        }
        else
        {
            Console.WriteLine($"Delta mode is {wheel.DeltaMode} (not page‑based).");
        }
    }
}
