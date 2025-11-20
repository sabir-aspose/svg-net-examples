using System;
using System.Collections.Generic;
using Aspose.Svg;
using Aspose.Svg.Dom.Events;

class Program
{
    static void Main()
    {
        // Create a KeyboardEvent that mimics a right‑Shift press.
        // The eventInit dictionary can contain the "location" entry.
        var init = new Dictionary<string, object>
        {
            // 2 is the value defined for DOM_KEY_LOCATION_RIGHT
            { "location", KeyboardEvent.DOM_KEY_LOCATION_RIGHT },
            { "key", "Shift" },
            { "code", "ShiftRight" }
        };

        KeyboardEvent ke = new KeyboardEvent("keydown", init);

        // Inspect the location
        Console.WriteLine($"Key: {ke.Key}");
        Console.WriteLine($"Code: {ke.Code}");
        Console.WriteLine($"Location value: {ke.Location}");

        // Decide if it was the right‑hand key
        if (ke.Location == KeyboardEvent.DOM_KEY_LOCATION_RIGHT)
        {
            Console.WriteLine("The key originated from the RIGHT side of the keyboard.");
        }
        else
        {
            Console.WriteLine("The key originated from another location.");
        }
    }
}
