using System;
using System.Collections.Generic;
using Aspose.Svg;
using Aspose.Svg.Dom.Events;

class Program
{
    static void Main()
    {
        // Create a simple mouse event – e.g. a "mousedown" event.
        // The second argument can contain any initialisation dictionary,
        // but for this demo we only need the type.
        MouseEvent mouseDown = new MouseEvent("mousedown");

        // The Button property tells which button triggered the event.
        // For a freshly‑created event the default is 0 (left button).
        short button = mouseDown.Button;

        Console.WriteLine($"Mouse button that fired the event: {button}");
        // Output:
        //   Mouse button that fired the event: 0
    }
}
