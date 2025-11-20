using System;
using System.Collections.Generic;
using Aspose.Svg;
using Aspose.Svg.Dom.Events;

class Program
{
    static void Main()
    {
        // 1. Create an event‑initialisation dictionary with the desired values
        var init = new Dictionary<string, object>
        {
            { "key", "a" },          // printable character
            { "code", "KeyA" },      // physical key identifier
            { "altKey", true },      // Alt modifier is pressed
            { "repeat", false },     // first press, not a repeat
            { "location", 0UL },     // standard key location
            { "isComposing", false }
        };

        // 2. Instantiate a KeyboardEvent of type "keydown"
        KeyboardEvent keyDown = new KeyboardEvent("keydown", init);

        // 3. Read some of the populated properties
        Console.WriteLine($"Key: {keyDown.Key}");
        Console.WriteLine($"Code: {keyDown.Code}");
        Console.WriteLine($"Alt pressed: {keyDown.AltKey}");
        Console.WriteLine($"Is repeat: {keyDown.Repeat}");
        Console.WriteLine($"Location: {keyDown.Location}");
        Console.WriteLine($"Is composing: {keyDown.IsComposing}");
    }
}
