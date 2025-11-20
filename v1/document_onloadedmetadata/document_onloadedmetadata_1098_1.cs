using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Create a new SVG document (empty for the demo)
        Document doc = new Document();

        // Subscribe to the OnLoadedMetadata event
        doc.OnLoadedMetadata += Doc_OnLoadedMetadata;

        // Load an SVG file – this triggers the metadata‑loading phase
        // (any overload that reads a file/stream will raise the event)
        doc.Load("sample.svg");

        // Keep the console window open
        Console.WriteLine("Processing finished.");
    }

    // Event handler – runs when the document’s metadata is ready
    private static void Doc_OnLoadedMetadata(object sender, EventArgs e)
    {
        var doc = (Document)sender;

        // Example: output the intrinsic size that was read from the SVG metadata
        Console.WriteLine($"Metadata loaded – width: {doc.Width}, height: {doc.Height}");
    }
}
