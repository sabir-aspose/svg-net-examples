using System;
using System.Collections.Generic;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Events;

class Program
{
    static void Main()
    {
        // 1. Create a tiny SVG document.
        var doc = new Document();
        var svg = doc.RootElement;

        // 2. Add a rectangle that can receive focus (tabindex makes it focusable).
        var rect = doc.CreateElement("rect");
        rect.SetAttribute("x", "10");
        rect.SetAttribute("y", "10");
        rect.SetAttribute("width", "120");
        rect.SetAttribute("height", "60");
        rect.SetAttribute("fill", "lightgreen");
        rect.SetAttribute("tabindex", "0");          // <-- focusable
        svg.AppendChild(rect);

        // 3. Subscribe to the C# focus event.
        rect.OnFocus += (sender, e) =>
        {
            // The event object is a FocusEvent.
            var fe = e as FocusEvent;
            Console.WriteLine("Rectangle received focus.");

            // 4. Use FocusEvent properties.
            Console.WriteLine($"Bubbles   : {fe?.Bubbles}");
            Console.WriteLine($"Cancelable: {fe?.Cancelable}");
            Console.WriteLine($"CurrentTarget: {fe?.CurrentTarget}");
            Console.WriteLine($"RelatedTarget : {fe?.RelatedTarget}");
        };

        // 5. (Optional) Create a FocusEvent manually – useful when you need to
        //    dispatch a synthetic event.
        var init = new Dictionary<string, object>
        {
            { "bubbles", true },
            { "cancelable", true }
        };
        var syntheticFocus = new FocusEvent("focus", init);

        // 6. Dispatch the synthetic event (the IEventTarget interface provides DispatchEvent).
        //    This line demonstrates the API; in a real UI the user would cause the focus.
        rect.DispatchEvent(syntheticFocus);

        // 7. Save the SVG (not required for the event demo).
        doc.Save("focus-demo.svg");
    }
}
