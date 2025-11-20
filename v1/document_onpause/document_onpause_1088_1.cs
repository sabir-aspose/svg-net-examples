using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load an SVG file (any SVG that contains a media element)
        Document doc = new Document("sample.svg");

        // Attach a handler to the OnPause event
        doc.OnPause += Document_OnPause;

        // At this point the handler will be invoked automatically
        // when the SVG document fires a pause event (e.g., user pauses a video).

        // Keep the console alive so we can see the output
        Console.WriteLine("Press any key to exit...");
        Console.ReadKey();
    }

    // The method that will be called when the pause event occurs
    private static void Document_OnPause(object sender, DOMEventArgs e)
    {
        Console.WriteLine("SVG document reported a pause event.");
    }
}
