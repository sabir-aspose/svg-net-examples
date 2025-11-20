using System;
using System.Collections.Generic;
using Aspose.Svg.Dom.Events;

class Program
{
    static void Main()
    {
        // 1️⃣ Initialise the event‑init dictionary.
        var init = new Dictionary<string, object>
        {
            // The key name used by the SVG DOM for the location attribute is "location".
            // We set it to the constant that represents the left key location.
            { "location", KeyboardEvent.DOM_KEY_LOCATION_LEFT }
        };

        // 2️⃣ Create a KeyboardEvent (type = "keydown").
        KeyboardEvent keyEvent = new KeyboardEvent("keydown", init);

        // 3️⃣ Inspect the Location property.
        Console.WriteLine($"Location value: {keyEvent.Location}");

        // 4️⃣ Determine if it is the left side.
        bool isLeft = keyEvent.Location == KeyboardEvent.DOM_KEY_LOCATION_LEFT;
        Console.WriteLine(isLeft
            ? "The key originated from the LEFT side of the keyboard."
            : "The key did NOT originate from the left side.");
    }
}
