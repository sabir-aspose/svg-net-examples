using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Events;

class Program
{
    static void Main()
    {
        // 1. Load or create an SVG document.
        var svg = new SvgDocument();                     // empty document
        var rect = svg.CreateElement("rect");            // <rect/>
        rect.SetAttribute("x", "10");
        rect.SetAttribute("y", "10");
        rect.SetAttribute("width", "100");
        rect.SetAttribute("height", "50");
        rect.SetAttribute("fill", "steelblue");
        svg.RootElement.AppendChild(rect);

        // 2. Register a click‑event handler.
        rect.AddEventListener("click", e =>
        {
            // The event object is a MouseEvent.
            var mouse = e as MouseEvent;
            if (mouse != null && mouse.MetaKey)
                Console.WriteLine("Meta key was held while clicking the rectangle.");
            else
                Console.WriteLine("Meta key was NOT held.");
        });

        // 3. (Optional) Simulate a click with the Meta key pressed.
        var init = new System.Collections.Generic.Dictionary<string, object>
        {
            { "metaKey", true }          // tells the MouseEvent that Meta was down
        };
        var simulated = new MouseEvent("click", init);
        rect.DispatchEvent(simulated);   // fires the handler above
    }
}
