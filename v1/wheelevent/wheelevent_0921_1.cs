using System;
using System.Collections.Generic;
using Aspose.Svg;
using Aspose.Svg.Dom.Events;

class Program
{
    static void Main()
    {
        // 1️⃣ Create an init dictionary with the values we want the event to carry.
        var init = new Dictionary<string, object>
        {
            { "deltaX",  0.0 },          // no horizontal scroll
            { "deltaY",  120.0 },        // typical vertical wheel step
            { "deltaZ",  0.0 },
            { "deltaMode", WheelEvent.DOM_DELTA_PIXEL } // units are pixels
        };

        // 2️⃣ Construct the wheel event – the type is "wheel" (the standard DOM name).
        WheelEvent wheel = new WheelEvent("wheel", init);

        // 3️⃣ Read the information that the event carries.
        Console.WriteLine($"DeltaX = {wheel.DeltaX}");
        Console.WriteLine($"DeltaY = {wheel.DeltaY}");
        Console.WriteLine($"DeltaZ = {wheel.DeltaZ}");
        Console.WriteLine($"DeltaMode = {wheel.DeltaMode} (0 = pixel, 1 = line, 2 = page)");
    }
}
