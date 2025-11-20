using System;
using System.Collections.Generic;
using Aspose.Svg;
using Aspose.Svg.Dom.Events;

class Program
{
    static void Main()
    {
        // 1. Prepare the initialization dictionary.
        //    The keys follow the DOM WheelEvent spec: "deltaX", "deltaY", "deltaZ", "deltaMode".
        var init = new Dictionary<string, object>
        {
            { "deltaX", 0.0 },          // no horizontal scroll
            { "deltaY", -120.0 },       // scroll up (negative value)
            { "deltaZ", 0.0 },          // no Z‑axis scroll
            { "deltaMode", WheelEvent.DOM_DELTA_PIXEL } // values are in pixels
        };

        // 2. Create the WheelEvent instance.
        var wheel = new WheelEvent("wheel", init);

        // 3. Read the properties.
        Console.WriteLine($"DeltaX   : {wheel.DeltaX}");
        Console.WriteLine($"DeltaY   : {wheel.DeltaY}");
        Console.WriteLine($"DeltaZ   : {wheel.DeltaZ}");
        Console.WriteLine($"DeltaMode: {wheel.DeltaMode} (pixel = {WheelEvent.DOM_DELTA_PIXEL})");
    }
}
