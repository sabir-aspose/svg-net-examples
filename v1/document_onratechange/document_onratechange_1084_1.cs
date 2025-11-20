using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load an SVG file (any SVG that contains a media/animation element)
        var doc = new Document("sample.svg");

        // Subscribe to the rate‑change event
        doc.OnRateChange += OnRateChanged;

        // (Optional) trigger a rate change – this depends on the SVG content.
        // For demonstration we just call a method that would normally
        // change the playback rate, e.g., a script inside the SVG.
        // Here we only show the subscription; the actual change is
        // performed by the SVG runtime when the document is rendered.

        Console.WriteLine("Document loaded – waiting for rate changes...");
        // Keep the console alive while the SVG is being processed/rendered
        Console.ReadKey();
    }

    // Event handler matching the DOMEventHandler delegate
    private static void OnRateChanged(object sender, EventArgs e)
    {
        Console.WriteLine("Playback rate of the SVG document has changed.");
    }
}
