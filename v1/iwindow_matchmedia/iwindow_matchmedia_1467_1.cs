using System;
using Aspose.Svg;                 // Core SVG types (e.g., SvgDocument)
using Aspose.Svg.Dom;            // IBrowsingContext
using Aspose.Svg.Window;         // IWindow, MediaQueryList

class Program
{
    static void Main()
    {
        // 1. Load an SVG document (any valid SVG file)
        var svgDoc = new SvgDocument("example.svg");

        // 2. Obtain the window that belongs to the document’s browsing context
        IWindow window = ((IBrowsingContext)svgDoc).Window;

        // 3. Create a MediaQueryList for a media query string
        MediaQueryList mq = window.MatchMedia("(max-width: 600px)");

        // 4. Show the query that was registered
        Console.WriteLine($"Media query: {mq.Media}");

        // 5. React to changes – the event fires when the query’s match state changes
        mq.OnChange += (sender, args) =>
        {
            // In a real scenario the library updates the match state internally.
            // Here we simply report that the state changed.
            Console.WriteLine("Media query match state changed.");
        };

        // The library will raise OnChange automatically when the SVG viewport
        // size changes (e.g., after calling svgDoc.RootElement.SetAttribute(...)).
        // No further code is required for the demo.
    }
}
