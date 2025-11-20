using System;
using Aspose.Svg;
using Aspose.Svg.Window;

class ResizeListener : IEventListener
{
    // The IEventListener interface requires a method that will be called on the event.
    // The exact method name/signature is defined by the library; here we use a generic handler.
    public void HandleEvent(Event ev)   // placeholder – use the real method defined by IEventListener
    {
        Console.WriteLine($"Media query match changed: {ev.Type}");
    }
}

class Program
{
    static void Main()
    {
        // Create a window (required to work with MediaQueryList)
        var window = new Window();

        // Create a MediaQueryList for a simple query, e.g., "(max-width: 600px)"
        MediaQueryList mq = window.MatchMedia("(max-width: 600px)");

        // Instantiate the listener
        var listener = new ResizeListener();

        // Register the listener – it will be called when the query result changes
        mq.AddListener(listener);
        Console.WriteLine("Listener added.");

        // ... code that may cause the media query to change ...

        // When the listener is no longer needed, detach it
        mq.RemoveListener(listener);
        Console.WriteLine("Listener removed.");
    }
}
