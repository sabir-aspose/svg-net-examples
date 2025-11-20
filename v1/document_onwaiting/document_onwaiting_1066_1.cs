using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load an SVG that contains a <video> or <audio> element.
        // (Replace "sample.svg" with the path to your file.)
        var doc = new SVGDocument("sample.svg");

        // Subscribe to the OnWaiting event.
        doc.OnWaiting += Document_OnWaiting;

        // Start asynchronous navigation so that media can start playing.
        // The document will fire OnWaiting when buffering occurs.
        doc.Navigate();

        // Keep the console alive while the async operation runs.
        Console.WriteLine("Press any key to exit...");
        Console.ReadKey();
    }

    // Event handler – runs each time the SVG media reports a waiting (buffering) state.
    private static void Document_OnWaiting(object sender, DOMEventArgs e)
    {
        Console.WriteLine("OnWaiting event fired – media is buffering.");
    }
}
