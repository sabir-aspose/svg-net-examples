using System;
using System.Collections.Generic;
using Aspose.Svg.Dom.Events;

class Program
{
    static void Main()
    {
        // Create a mouse event that simulates a click.
        // The second argument is the event‑initialisation dictionary.
        // Supplying "shiftKey" = true means the Shift key was held.
        IDictionary<string, object> init = new Dictionary<string, object>
        {
            { "shiftKey", true }          // <-- Shift key state
        };

        MouseEvent mouseEvt = new MouseEvent("click", init);

        // Read the ShiftKey property
        if (mouseEvt.ShiftKey)
            Console.WriteLine("Shift key was pressed during the mouse event.");
        else
            Console.WriteLine("Shift key was NOT pressed.");
    }
}
