using System;
using System.Collections.Generic;
using Aspose.Svg.Dom.Events;   // UIEvent, FocusEvent, etc.

class Program
{
    static void Main()
    {
        // 1. Create an event‑initialization dictionary that contains the "detail" value.
        var init = new Dictionary<string, object>
        {
            // For a mouse‑click event the detail could be the click count.
            { "detail", 2L }          // long value – here we simulate a double‑click.
        };

        // 2. Instantiate a UIEvent (or a derived event such as FocusEvent) with the dictionary.
        UIEvent uiEvent = new UIEvent("click", init);

        // 3. Access the Detail property – it reflects the value we supplied.
        Console.WriteLine($"Event type : {uiEvent.Type}");
        Console.WriteLine($"Detail value: {uiEvent.Detail}");   // prints 2
    }
}
