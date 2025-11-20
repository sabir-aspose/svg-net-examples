using System;
using System.Collections.Generic;
using Aspose.Svg;
using Aspose.Svg.Dom.Events;

class Program
{
    static void Main()
    {
        // 1️⃣  Build the event‑initialization dictionary.
        //    The key name must be "metaKey" (case‑sensitive) and the value a bool.
        var initDict = new Dictionary<string, object>
        {
            { "metaKey", true }          // simulate that the Meta key is pressed
        };

        // 2️⃣  Create a KeyboardEvent of type "keydown" with the dictionary.
        KeyboardEvent keyEvent = new KeyboardEvent("keydown", initDict);

        // 3️⃣  Read the MetaKey property.
        Console.WriteLine($"Event type : {keyEvent.Type}");
        Console.WriteLine($"Meta key active? {keyEvent.MetaKey}");
        // Output:
        // Event type : keydown
        // Meta key active? True
    }
}
