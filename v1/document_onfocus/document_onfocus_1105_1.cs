using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Events;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new Document();

        // 2. Attach a handler to the OnFocus event
        doc.OnFocus += Document_OnFocus;

        // 3. Create a FocusEvent and dispatch it to the document
        //    (FocusEvent type string must be "focus")
        var focusEvt = new FocusEvent("focus");
        // The Document class implements IEventTarget, so we can call DispatchEvent.
        // (DispatchEvent is part of the DOM API and is available on IEventTarget.)
        ((IEventTarget)doc).DispatchEvent(focusEvt);
    }

    // Event handler – runs when the document receives focus
    private static void Document_OnFocus(object sender, Event evt)
    {
        Console.WriteLine($"Document received a focus event. Type = {evt.Type}");
    }
}
