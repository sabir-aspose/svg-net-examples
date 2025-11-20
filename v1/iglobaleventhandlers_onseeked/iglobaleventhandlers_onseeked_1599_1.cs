using System;
using Aspose.Svg;               // Core namespace
using Aspose.Svg.Dom;           // Contains IGlobalEventHandlers and DOMEventHandler

class Program
{
    static void Main()
    {
        // Load an SVG that contains a <video> element (any element that implements IGlobalEventHandlers)
        var doc = new SVGDocument("sample.svg");

        // The root element (or any child) implements IGlobalEventHandlers.
        // Cast it to the interface so we can access the event.
        if (doc.RootElement is IGlobalEventHandlers handlers)
        {
            // Subscribe to the OnSeeked event
            handlers.OnSeeked += (sender, args) =>
            {
                Console.WriteLine("Seek operation completed.");
                // You can inspect 'sender' or 'args' here if needed.
            };

            // Normally the seek operation would be triggered by the SVG viewer.
            // For demonstration we just keep the program alive long enough to see the event.
            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }
        else
        {
            Console.WriteLine("Root element does not implement IGlobalEventHandlers.");
        }
    }
}
