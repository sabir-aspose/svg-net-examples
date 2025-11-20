using System;
using System.Collections.Generic;
using Aspose.Svg;
using Aspose.Svg.Dom.Events;

class Program
{
    static void Main()
    {
        // 1️⃣ Create an initialization dictionary and set the location to STANDARD
        var init = new Dictionary<string, object>
        {
            { "location", KeyboardEvent.DOM_KEY_LOCATION_STANDARD }   // ← standard location
        };

        // 2️⃣ Create a KeyboardEvent of type "keydown" with the dictionary
        KeyboardEvent keyEvent = new KeyboardEvent("keydown", init);

        // 3️⃣ Read the Location property – it will be the constant we set
        ulong loc = keyEvent.Location;

        // 4️⃣ Simple check
        if (loc == KeyboardEvent.DOM_KEY_LOCATION_STANDARD)
            Console.WriteLine("Key location is STANDARD (neither left/right nor numpad).");
        else
            Console.WriteLine($"Key location is {loc}.");
    }
}
