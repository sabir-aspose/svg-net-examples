using System;
using System.Collections.Generic;
using Aspose.Svg;
using Aspose.Svg.Dom.Events;

class Program
{
    static void Main()
    {
        // Create a KeyboardEvent that mimics a press of the "5" key on the numeric keypad
        var init = new Dictionary<string, object>
        {
            // The location is set to the constant that represents the keypad
            { "location", KeyboardEvent.DOM_KEY_LOCATION_NUMPAD },
            { "key", "5" },
            { "code", "Numpad5" }
        };

        KeyboardEvent keyEvent = new KeyboardEvent("keydown", init);

        // Inspect the event
        Console.WriteLine($"Key: {keyEvent.Key}");
        Console.WriteLine($"Code: {keyEvent.Code}");
        Console.WriteLine($"Location: {keyEvent.Location}");

        // Decide what to do based on the location
        if (keyEvent.Location == KeyboardEvent.DOM_KEY_LOCATION_NUMPAD)
        {
            Console.WriteLine("The key came from the numeric keypad.");
        }
        else
        {
            Console.WriteLine("The key came from a standard key location.");
        }
    }
}
