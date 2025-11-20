using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load an SVG that contains a media element (audio/video)
        var doc = new Document("media.svg");

        // Subscribe to the OnSeeked event
        doc.OnSeeked += Document_OnSeeked;

        // -----------------------------------------------------------------
        // At this point the SVG renderer will fire OnSeeked automatically
        // when a <audio> or <video> element finishes a seek operation.
        // -----------------------------------------------------------------

        // (Optional) Save the document – the event handling does not affect saving.
        doc.Save("output.svg");
    }

    // Event handler – called when the seek operation completes
    private static void Document_OnSeeked(object sender, DOMEventArgs e)
    {
        Console.WriteLine("Seek operation completed on a media element.");
    }
}
