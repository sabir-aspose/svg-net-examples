using System;
using System.Collections.Generic;
using Aspose.Svg;
using Aspose.Svg.Dom.Events;

class Program
{
    static void Main()
    {
        // 1. Create a dictionary that mimics the event‑init object.
        //    The key name "shiftKey" follows the DOM specification.
        var init = new Dictionary<string, object>
        {
            { "shiftKey", true }   // simulate that the Shift key is pressed
        };

        // 2. Build a KeyboardEvent (type = "keydown").
        KeyboardEvent keyDown = new KeyboardEvent("keydown", init);

        // 3. Read the ShiftKey property.
        Console.WriteLine($"Shift key active? {keyDown.ShiftKey}");

        // 4. For comparison, create an event without the modifier.
        var initNoShift = new Dictionary<string, object>
        {
            { "shiftKey", false }
        };
        KeyboardEvent keyUp = new KeyboardEvent("keyup", initNoShift);
        Console.WriteLine($"Shift key active? {keyUp.ShiftKey}");
    }
}
