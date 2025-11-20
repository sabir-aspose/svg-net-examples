using System;
using System.Collections.Generic;
using Aspose.Svg;
using Aspose.Svg.Dom.Events;

class Program
{
    static void Main()
    {
        // 1. Create a simple SVG document (required to have a DOM root)
        var svgDoc = new SVGDocument();
        var root = svgDoc.RootElement;

        // 2. Prepare an event‑initialization dictionary.
        //    Here we set the "altKey" flag to true to simulate the Alt key being pressed.
        var initDict = new Dictionary<string, object>
        {
            { "altKey", true }          // tells the KeyboardEvent that Alt was active
        };

        // 3. Create a KeyboardEvent of type "keydown" with the dictionary above.
        var keyEvent = new KeyboardEvent("keydown", initDict);

        // 4. Inspect the AltKey property.
        Console.WriteLine($"Alt key pressed? {keyEvent.AltKey}");

        // 5. (Optional) Dispatch the event to an element – this shows how it would be used
        //    in a real scenario. The element must be focusable; for the demo we just call
        //    DispatchEvent on the root element.
        root.DispatchEvent(keyEvent);
    }
}
