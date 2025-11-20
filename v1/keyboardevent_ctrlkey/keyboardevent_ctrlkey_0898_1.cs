using System;
using System.Collections.Generic;
using Aspose.Svg;
using Aspose.Svg.Dom.Events;

class Program
{
    static void Main()
    {
        // Create a simple SVG document (required to obtain an event target)
        var svgDoc = new SVGDocument();

        // Create a KeyboardEvent of type "keydown"
        // The dictionary can be used to initialise properties; here we leave it empty
        var init = new Dictionary<string, object>();
        KeyboardEvent keyEvent = new KeyboardEvent("keydown", init);

        // At this point the event has not been dispatched, so CtrlKey is false
        Console.WriteLine($"CtrlKey before dispatch: {keyEvent.CtrlKey}");

        // Simulate a user pressing Ctrl+K by manually setting the property
        // (Aspose.SVG does not expose a setter, so we recreate the event with the flag)
        init["ctrlKey"] = true;               // recognised key in the init dictionary
        var ctrlKEvent = new KeyboardEvent("keydown", init);

        Console.WriteLine($"CtrlKey after setting ctrlKey=true: {ctrlKEvent.CtrlKey}");
    }
}
