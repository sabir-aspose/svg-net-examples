using System;
using System.Collections.Generic;
using Aspose.Svg;
using Aspose.Svg.Dom.Events;

class Program
{
    static void Main()
    {
        // Create a KeyboardEvent that mimics pressing the left Shift key.
        var init = new Dictionary<string, object>
        {
            // The "location" entry is the only way to set the Location value.
            { "location", KeyboardEvent.DOM_KEY_LOCATION_LEFT }
        };
        KeyboardEvent kbEvent = new KeyboardEvent("keydown", init);

        // Read the location.
        ulong loc = kbEvent.Location;

        // Decide what to do based on the location.
        if (loc == KeyboardEvent.DOM_KEY_LOCATION_LEFT)
            Console.WriteLine("Key came from the LEFT side.");
        else if (loc == KeyboardEvent.DOM_KEY_LOCATION_RIGHT)
            Console.WriteLine("Key came from the RIGHT side.");
        else if (loc == KeyboardEvent.DOM_KEY_LOCATION_NUMPAD)
            Console.WriteLine("Key came from the NUMPAD.");
        else
            Console.WriteLine("Standard key location.");
    }
}
