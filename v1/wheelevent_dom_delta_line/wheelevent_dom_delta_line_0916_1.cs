using System;
using System.Collections.Generic;
using Aspose.Svg;
using Aspose.Svg.Dom.Events;

class WheelEventDemo
{
    static void Main()
    {
        // 1. Initialise a wheel event with a custom init dictionary.
        var init = new Dictionary<string, object>
        {
            // Example values – in a real scenario these come from the user agent.
            { "deltaY", 3.0 },          // scroll 3 lines
            { "deltaMode", WheelEvent.DOM_DELTA_LINE } // units are lines
        };

        WheelEvent wheel = new WheelEvent("wheel", init);

        // 2. Inspect the delta mode.
        ulong mode = wheel.DeltaMode;

        // 3. React according to the mode.
        if (mode == WheelEvent.DOM_DELTA_LINE)
        {
            Console.WriteLine($"Wheel scrolled {wheel.DeltaY} line(s).");
        }
        else if (mode == WheelEvent.DOM_DELTA_PIXEL)
        {
            Console.WriteLine($"Wheel scrolled {wheel.DeltaY} pixel(s).");
        }
        else if (mode == WheelEvent.DOM_DELTA_PAGE)
        {
            Console.WriteLine($"Wheel scrolled {wheel.DeltaY} page(s).");
        }
    }
}
