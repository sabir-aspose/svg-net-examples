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
            // Simulate an error that could happen while loading an SVG
            throw new InvalidOperationException("Invalid SVG content");
        }
        catch (Exception ex)
        {
            // 1️⃣ Create an ErrorEvent from the caught exception
            ErrorEvent errEvent = new ErrorEvent(ex);

            // 2️⃣ Access the information stored in the event
            Console.WriteLine("Error event created:");
            Console.WriteLine($"  Message : {errEvent.Message}");
            Console.WriteLine($"  Exception type : {errEvent.Error?.GetType().Name}");
            Console.WriteLine($"  Bubbles? : {errEvent.Bubbles}");
            Console.WriteLine($"  Cancelable? : {errEvent.Cancelable}");
            Console.WriteLine($"  LineNo : {errEvent.LineNo}");
            Console.WriteLine($"  ColNo  : {errEvent.ColNo}");
        }
    }
}
