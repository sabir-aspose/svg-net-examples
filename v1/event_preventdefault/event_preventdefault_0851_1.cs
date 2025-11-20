using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Events;

class Program
{
    static void Main()
    {
        // Load a simple SVG document
        var doc = new SVGDocument("sample.svg");

        // Attach a listener for the "click" event on the root element
        doc.RootElement.AddEventListener("click", OnRootClick, useCapture: false);

        // Simulate a click event (for demo purposes)
        var clickEvent = doc.CreateEvent("MouseEvent") as UIEvent;
        clickEvent?.InitEvent("click", bubbles: true, cancelable: true);
        doc.RootElement.DispatchEvent(clickEvent);
    }

    // Event handler that cancels the default click action
    private static void OnRootClick(Event ev)
    {
        // Verify that the event can be cancelled
        if (ev.Cancelable)
        {
            Console.WriteLine("Click event is cancelable – preventing default.");
            ev.PreventDefault();               // <-- cancel the default action
        }

        // After calling PreventDefault the flag is true
        Console.WriteLine($"DefaultPrevented = {ev.DefaultPrevented}");
    }
}
