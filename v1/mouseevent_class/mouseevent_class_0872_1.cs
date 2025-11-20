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
        var rect = doc.CreateElement("rect");
        rect.SetAttribute("x", "10");
        rect.SetAttribute("y", "10");
        rect.SetAttribute("width", "100");
        rect.SetAttribute("height", "50");
        rect.SetAttribute("fill", "orange");
        doc.RootElement.AppendChild(rect);

        // Attach a mouse‑over handler (IGlobalEventHandlers)
        ((IGlobalEventHandlers)rect).OnMouseOver += (sender, ev) =>
        {
            // The event argument is a MouseEvent
            var me = (MouseEvent)ev;
            Console.WriteLine($"Mouse over at ({me.ClientX}, {me.ClientY})");
            Console.WriteLine($"Screen pos: ({me.ScreenX}, {me.ScreenY})");
            Console.WriteLine($"Button: {me.Button}, Buttons mask: {me.Buttons}");
            Console.WriteLine($"Alt pressed? {me.AltKey}");
        };

        // Manually create a MouseEvent (e.g., a synthetic click)
        var init = new Dictionary<string, object>
        {
            { "clientX", 42L },
            { "clientY", 58L },
            { "button", 0L }          // left button
        };
        var syntheticClick = new MouseEvent("click", init);

        // Dispatch the synthetic event to the rectangle
        rect.DispatchEvent(syntheticClick);
    }
}
