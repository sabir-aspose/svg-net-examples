using System;
using Aspose.Svg;
using Aspose.Svg.Window;

class Program
{
    static void Main()
    {
        // Load an SVG document (any SVG will do)
        var doc = new Document("sample.svg");

        // Get the window associated with the document
        IWindow window = doc.Window;

        // Create a MediaQueryList for a simple query
        MediaQueryList mql = window.MatchMedia("(max-width: 600px)");

        // Show the initial match state
        Console.WriteLine($"Query: {mql.Media}");
        Console.WriteLine($"Matches now? {mql.Matches}");

        // Subscribe to changes – the event fires when the match state flips
        mql.OnChange += (sender, args) =>
        {
            Console.WriteLine($"Match state changed – now: {mql.Matches}");
        };

        // Force a re‑evaluation (e.g., change the viewport size)
        // In a real scenario the viewport would change; here we just call it
        // to illustrate that the event can be triggered.
        window.Resize(500, 400);   // width < 600 → should become true

        // Keep console open
        Console.ReadKey();
    }
}
