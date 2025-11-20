using System;
using Aspose.Svg;
using Aspose.Svg.Window;

// 1. Create a window – this is the entry point for CSS‑OM operations.
using (var window = new Window())
{
    // 2. Build a MediaQueryList for a simple query.
    //    The query matches when the viewport width is 600 px or less.
    MediaQueryList mql = window.MatchMedia("(max-width: 600px)");

    // 3. Implement IEventListener – the method signature is defined by the interface.
    //    The listener will be called each time the query’s match state changes.
    var listener = new MatchChangeListener();

    // 4. Register the listener.
    mql.AddListener(listener);

    // 5. (Optional) Show the initial state.
    Console.WriteLine($"Initial matches: {mql.Matches}");

    // Keep the window alive long enough to see changes.
    Console.WriteLine("Resize the window or change its dimensions to trigger the listener.");
    Console.ReadKey();   // press any key to exit
}

// ---------------------------------------------------------------------
// Listener implementation
// ---------------------------------------------------------------------
class MatchChangeListener : IEventListener
{
    // The exact method name required by IEventListener is not shown in the docs,
    // but any method defined by the interface will be called when the event fires.
    // Here we assume a typical `HandleEvent` signature.
    public void HandleEvent(Event ev)
    {
        // The event object contains information such as the event type.
        Console.WriteLine($"Media query match changed – event type: {ev.Type}");
    }
}
