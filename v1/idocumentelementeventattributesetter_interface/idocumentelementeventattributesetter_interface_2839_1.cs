using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Events;

class Program
{
    // Simple listener that prints the event type.
    class ConsoleListener : IEventListener
    {
        public void HandleEvent(Event @event)
        {
            Console.WriteLine($"Event fired: {@event.Type}");
        }
    }

    static void Main()
    {
        // 1. Load an SVG document (any valid SVG string works).
        var svg = @"<svg xmlns='http://www.w3.org/2000/svg' width='100' height='100'>
                        <rect id='myRect' width='100' height='100' fill='red'/>
                    </svg>";
        using var document = new Document(svg);

        // 2. Get the element we want to work with and cast to IEventTarget.
        var rect = document.GetElementById("myRect") as IEventTarget;
        if (rect == null) throw new InvalidOperationException("Element not found or not an event target.");

        // 3. Create a UIEvent instance via IDocumentEvent.
        var docEvent = (IDocumentEvent)document;               // Document implements IDocumentEvent
        var uiEvent = (UIEvent)docEvent.CreateEvent("UIEvent"); // event type string must be supported
        uiEvent.InitEvent("click", true, true);                // initialise (bubbles, cancelable)

        // 4. Register the listener.
        rect.AddEventListener("click", new ConsoleListener());

        // 5. Dispatch the event – the listener will be invoked.
        ((IEventTarget)rect).DispatchEvent(uiEvent);
    }
}
