using System;
using System.Collections.Generic;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Events;

class Program
{
    static void Main()
    {
        // Load a simple SVG document (or create a new one)
        var doc = new SVGDocument();
        var circle = doc.CreateElementNS(SVGNamespace.SVG, "circle");
        circle.SetAttribute("cx", "50");
        circle.SetAttribute("cy", "50");
        circle.SetAttribute("r", "30");
        circle.SetAttribute("fill", "orange");
        doc.RootElement.AppendChild(circle);

        // Attach a mouse‑out handler to the circle
        circle.OnMouseOut += (sender, e) =>
        {
            var me = (MouseEvent)e;
            Console.WriteLine($"Mouse out at client ({me.ClientX}, {me.ClientY})");
            // Cancel any default action (just for demo)
            me.PreventDefault();
        };

        // -------------------------------------------------
        // Manually create and dispatch a MouseEvent
        // -------------------------------------------------
        // Initialise the event with type "mouseout"
        var init = new Dictionary<string, object>
        {
            // The properties below are read‑only in the API,
            // but the dictionary can be used to set standard UIEvent fields.
            // Here we only need the type; coordinates are supplied by the runtime.
        };
        var mouseOut = new MouseEvent("mouseout", init);

        // Dispatch the event to the circle element
        // (the element implements EventTarget)
        ((EventTarget)circle).DispatchEvent(mouseOut);
    }
}
