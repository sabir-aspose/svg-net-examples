using System;
using System.Collections.Generic;
using Aspose.Svg;
using Aspose.Svg.Dom.Events;

class Program
{
    static void Main()
    {
        // 1. Create the event – type is "input"
        var initDict = new Dictionary<string, object>
        {
            // any custom data you want to carry with the event
            { "detail", "User typed something" }
        };
        InputEvent inputEvt = new InputEvent("input", initDict);

        // 2. Initialise the standard event flags
        //    (bubbles = true, cancelable = true)
        inputEvt.InitEvent("input", true, true);

        // 3. Inspect the read‑only properties
        Console.WriteLine($"Bubbles: {inputEvt.Bubbles}");
        Console.WriteLine($"Cancelable: {inputEvt.Cancelable}");
        Console.WriteLine($"CurrentTarget: {inputEvt.CurrentTarget}");

        // 4. Optionally cancel the default action
        if (inputEvt.Cancelable)
            inputEvt.PreventDefault();

        // 5. (Illustrative) stop further propagation
        inputEvt.StopPropagation();
    }
}
