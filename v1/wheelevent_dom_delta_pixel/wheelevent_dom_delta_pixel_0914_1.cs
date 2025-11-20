using System;
using System.Collections.Generic;
using Aspose.Svg;
using Aspose.Svg.Dom.Events;

class WheelEventDemo
{
    static void Main()
    {
        // 1. Create a wheel event – type can be any string, e.g. "wheel".
        //    An optional init dictionary can be supplied; here we omit it.
        WheelEvent wheel = new WheelEvent("wheel");

        // 2. Check the delta mode.
        //    DeltaMode is a ulong; compare it with the constant DOM_DELTA_PIXEL.
        if (wheel.DeltaMode == WheelEvent.DOM_DELTA_PIXEL)
        {
            // 3. The deltas are expressed in pixels.
            Console.WriteLine("Delta mode: PIXEL");
            Console.WriteLine($"DeltaX = {wheel.DeltaX} px");
            Console.WriteLine($"DeltaY = {wheel.DeltaY} px");
            Console.WriteLine($"DeltaZ = {wheel.DeltaZ} px");
        }
        else
        {
            // 4. Other possible modes are DOM_DELTA_LINE or DOM_DELTA_PAGE.
            Console.WriteLine($"Delta mode is not pixel (value = {wheel.DeltaMode})");
        }
    }
}
