using System;
using System.Collections.Generic;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Events;

class Program
{
    static void Main()
    {
        // 1. Load an SVG document (any simple SVG will do)
        var doc = new SVGDocument("sample.svg");

        // 2. Pick an element that can receive input – here we use the root <svg> element
        IEventTarget target = doc.RootElement;

        // 3. Attach an 'input' listener (the listener receives a generic Event,
        //    we cast it to InputEvent to read its properties)
        target.AddEventListener("input", ev =>
        {
            var ie = ev as InputEvent;
            Console.WriteLine($"Input event fired – Bubbles:{ie?.Bubbles}, Cancelable:{ie?.Cancelable}");
        }, useCapture: false);

        // 4. Create the InputEvent.
        //    The second argument is an initialization dictionary – we set both flags to true.
        var init = new Dictionary<string, object>
        {
            { "bubbles", true },
            { "cancelable", true }
        };
        var inputEvent = new InputEvent("input", init);

        // 5. Dispatch the event to the target element.
        target.DispatchEvent(inputEvent);
    }
}
