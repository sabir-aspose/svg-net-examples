using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Events;

class Program
{
    static void Main()
    {
        // Load an SVG document (any simple SVG will do)
        var doc = new SVGDocument("sample.svg");

        // Attach a mouse‑down handler to the root <svg> element
        doc.RootElement.AddEventListener("mousedown", OnMouseDown, false);

        // Simulate a mouse event – in a real app the browser/renderer would raise it
        // Here we create it manually just to show how Buttons is read
        var init = new System.Collections.Generic.Dictionary<string, object>
        {
            // 3 = left (1) + right (2) buttons pressed
            { "buttons", (ushort)3 }
        };
        var mouseEvent = new MouseEvent("mousedown", init);
        doc.RootElement.DispatchEvent(mouseEvent);
    }

    // Event handler that reads the Buttons property
    private static void OnMouseDown(Event ev)
    {
        var me = ev as MouseEvent;
        if (me == null) return;

        ushort mask = me.Buttons;               // ← the bit‑mask
        bool left   = (mask & 0x1) != 0;         // bit 0 – left button
        bool right  = (mask & 0x2) != 0;         // bit 1 – right button
        bool middle = (mask & 0x4) != 0;         // bit 2 – middle button

        Console.WriteLine($"Buttons mask: {mask}");
        Console.WriteLine($"Left: {left}, Right: {right}, Middle: {middle}");
    }
}
