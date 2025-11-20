using System;
using System.Collections.Generic;
using Aspose.Svg;
using Aspose.Svg.Dom.Events;

class Program
{
    static void Main()
    {
        try
        {
            // Simulate some SVG‑related operation that throws.
            throw new InvalidOperationException("Invalid SVG content");
        }
        catch (Exception ex)
        {
            // 1️⃣ Create an ErrorEvent from the caught exception.
            ErrorEvent errEvent = new ErrorEvent(ex);

            // 2️⃣ Read the information that the event carries.
            Console.WriteLine($"Error object type : {errEvent.Error.GetType().Name}");
            Console.WriteLine($"Message           : {ex.Message}");
            Console.WriteLine($"Event.Message     : {errEvent.Message}");
            Console.WriteLine($"LineNo (default)  : {errEvent.LineNo}");
            Console.WriteLine($"ColNo  (default)  : {errEvent.ColNo}");
            Console.WriteLine($"Bubbles?          : {errEvent.Bubbles}");
            Console.WriteLine($"Cancelable?       : {errEvent.Cancelable}");

            // 3️⃣ (Optional) stop further propagation if the event were being dispatched.
            errEvent.StopPropagation();
        }
    }
}
