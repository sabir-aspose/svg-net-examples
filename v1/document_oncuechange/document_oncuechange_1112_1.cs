using System;
using Aspose.Svg;               // Core namespace
using Aspose.Svg.Dom;           // Document, DOMEventHandler, etc.

class Program
{
    static void Main()
    {
        // Load an SVG document (replace with your own file)
        Document svgDoc = new Document("sample.svg");

        // Subscribe to the OnCueChange event
        svgDoc.OnCueChange += OnCueChanged;

        // At this point the document is ready.
        // When a cue change happens during rendering/animation,
        // the handler will be invoked automatically.
        // For demonstration we just keep the console open.
        Console.WriteLine("SVG loaded – waiting for cue changes...");
        Console.ReadLine();   // keep the app alive
    }

    // Event handler matching the DOMEventHandler delegate signature
    private static void OnCueChanged(object sender, DOMEventArgs e)
    {
        Console.WriteLine("CueChange event fired at {0}", DateTime.Now);
    }
}
