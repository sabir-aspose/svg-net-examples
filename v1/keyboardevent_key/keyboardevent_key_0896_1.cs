using System;
using System.Collections.Generic;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Events;

class Program
{
    static void Main()
    {
        // 1. Load a tiny SVG document (or create one)
        var svg = new SVGDocument();
        var rect = svg.CreateElement("rect") as SVGRectElement;
        rect.SetAttribute("width", "100");
        rect.SetAttribute("height", "100");
        rect.SetAttribute("fill", "lightblue");
        svg.RootElement.AppendChild(rect);

        // 2. Build the event‑initialization dictionary.
        //    The key name must be "key" – this is the standard name used by the DOM.
        var init = new Dictionary<string, object>
        {
            { "key", "Enter" },          // simulate pressing the Enter key
            { "altKey", false },
            { "ctrlKey", false }
        };

        // 3. Create a KeyboardEvent of type "keydown"
        var kbEvent = new KeyboardEvent("keydown", init);

        // 4. Dispatch the event to the rectangle (the element that has focus)
        rect.DispatchEvent(kbEvent);

        // 5. Read the Key property – it will contain the value we supplied.
        Console.WriteLine($"KeyboardEvent.Key = \"{kbEvent.Key}\"");
        // Output: KeyboardEvent.Key = "Enter"
    }
}
