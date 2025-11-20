using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Events;

class Program
{
    static void Main()
    {
        // Load an SVG document
        var doc = new SVGDocument("sample.svg");

        // Create a custom event (e.g., a click event)
        var clickEvent = (Event)doc.CreateEvent("MouseEvent");
        clickEvent.InitEvent("click", bubbles: true, cancelable: true);

        // Dispatch the event on the root element
        var root = doc.RootElement;
        root.DispatchEvent(clickEvent);

        // Check whether the event was trusted (if the property existed)
        // bool trusted = clickEvent.IsTrusted;   // <-- would be the call
        // Console.WriteLine($"Event trusted? {trusted}");
    }
}
