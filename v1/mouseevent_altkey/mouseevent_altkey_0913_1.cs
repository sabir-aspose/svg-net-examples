using System;
using System.Collections.Generic;
using Aspose.Svg;
using Aspose.Svg.Dom.Events;

class Program
{
    static void Main()
    {
        // Create an event‑initialization dictionary that sets the Alt key flag.
        var init = new Dictionary<string, object>
        {
            { "altKey", true }          // simulate that Alt was held down
        };

        // Construct a MouseEvent of type "click" with the above init data.
        MouseEvent mouseEvt = new MouseEvent("click", init);

        // Read the AltKey property – it reflects the value we supplied.
        bool altWasPressed = mouseEvt.AltKey;

        Console.WriteLine($"Alt key pressed? {altWasPressed}");
    }
}
