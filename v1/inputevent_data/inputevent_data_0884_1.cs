using System;
using System.Collections.Generic;
using Aspose.Svg;
using Aspose.Svg.Dom.Events;

class Program
{
    static void Main()
    {
        // 1. Prepare the initialization dictionary – the key "data" holds the characters.
        var init = new Dictionary<string, object>
        {
            { "data", "Hello 🌍" }   // any Unicode text you want the event to carry
        };

        // 2. Create the InputEvent (type is "input").
        InputEvent inputEvt = new InputEvent("input", init);

        // 3. Read the Data property – this is what the event carries.
        Console.WriteLine($"InputEvent.Data = \"{inputEvt.Data}\"");
        // Output: InputEvent.Data = "Hello 🌍"
    }
}
