using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Events;

class Program
{
    static void Main()
    {
        // Load a simple SVG document (or create a new one)
        var doc = new Document(@"sample.svg");

        // Subscribe to the document‑level focus event
        doc.OnFocus += (sender, args) =>
        {
            // The event argument is a FocusEvent
            var focusEvt = (FocusEvent)args;

            // The element that is gaining focus (or losing it)
            EventTarget related = focusEvt.RelatedTarget;

            // Show its tag name – useful for debugging
            Console.WriteLine($"Focus event: related target = {related?.NodeName ?? "null"}");
        };

        // Force a focus change to see the handler in action
        // (e.g., focus the first <rect> element)
        var rect = doc.RootElement.GetElementsByTagName("rect")[0] as IEventTarget;
        rect?.Focus();

        // Save the (unchanged) document – the focus handling is purely in‑memory
        doc.Save("output.svg");
    }
}
