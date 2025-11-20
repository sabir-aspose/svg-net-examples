using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Events;

class Program
{
    static void Main()
    {
        // Load a simple SVG that contains a <form> element.
        // (Any element that implements IGlobalEventHandlers can be used.)
        var doc = new SVGDocument("sample.svg");

        // Find the <form> element – it implements IGlobalEventHandlers.
        var form = (ISVGFormElement)doc.GetElementById("myForm");

        // Subscribe to the OnReset event.
        form.OnReset += Form_OnReset;

        // (In a real scenario the reset would be triggered by the SVG UI.
        //  For demonstration we raise the event manually.)
        var resetEvent = new DOMEvent("reset", true, true);
        form.DispatchEvent(resetEvent);
    }

    // Event‑handler that will be called when the form is reset.
    private static void Form_OnReset(object sender, DOMEvent e)
    {
        Console.WriteLine("Form has been reset – custom logic executed.");
    }
}
