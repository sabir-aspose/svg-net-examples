using System;
using System.Collections.Generic;
using Aspose.Svg;
using Aspose.Svg.Dom.Events;

class WheelEventDemo
{
    static void Main()
    {
        // 1️⃣ Build an initialization dictionary.
        //    The keys follow the DOM WheelEventInit dictionary names.
        var init = new Dictionary<string, object>
        {
            // Example delta values (in the unit we will specify below)
            { "deltaX",  120.0 },
            { "deltaY", -30.0 },
            // Choose the unit of measurement – here we use lines.
            { "deltaMode", WheelEvent.DOM_DELTA_LINE }
        };

        // 2️⃣ Create the wheel event (type can be any string, e.g. "wheel").
        WheelEvent wheel = new WheelEvent("wheel", init);

        // 3️⃣ Inspect the delta mode.
        ulong mode = wheel.DeltaMode;
        Console.WriteLine($"DeltaMode = {mode}");

        // 4️⃣ React according to the unit.
        if (mode == WheelEvent.DOM_DELTA_PIXEL)
            Console.WriteLine("Values are in pixels.");
        else if (mode == WheelEvent.DOM_DELTA_LINE)
            Console.WriteLine("Values are in lines.");
        else if (mode == WheelEvent.DOM_DELTA_PAGE)
            Console.WriteLine("Values are in pages.");

        // 5️⃣ Use the delta values (they are already in the chosen unit).
        Console.WriteLine($"DeltaX = {wheel.DeltaX}");
        Console.WriteLine($"DeltaY = {wheel.DeltaY}");
    }
}
