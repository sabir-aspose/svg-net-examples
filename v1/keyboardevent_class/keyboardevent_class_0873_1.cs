using System;
using System.Collections.Generic;
using Aspose.Svg;
using Aspose.Svg.Dom.Events;

class Program
{
    static void Main()
    {
        // 1️⃣ Create a KeyboardEvent of type "keydown"
        var init = new Dictionary<string, object>
        {
            { "key", "a" },          // logical key value
            { "code", "KeyA" },      // physical key code
            { "altKey", true },      // Alt was pressed
            { "repeat", false }      // first press, not auto‑repeat
        };
        KeyboardEvent ke = new KeyboardEvent("keydown", init);

        // 2️⃣ Initialise the base UIEvent (type, canBubble, cancelable)
        ke.InitEvent("keydown", true, true);

        // 3️⃣ Inspect the event data
        Console.WriteLine($"Key: {ke.Key}");
        Console.WriteLine($"Code: {ke.Code}");
        Console.WriteLine($"Alt pressed: {ke.AltKey}");
        Console.WriteLine($"Is repeat: {ke.Repeat}");
        Console.WriteLine($"Is composing: {ke.IsComposing}");

        // 4️⃣ Cancel the default action (if any)
        ke.PreventDefault();
    }
}
