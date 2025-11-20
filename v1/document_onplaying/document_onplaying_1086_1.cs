using System;
using Aspose.Svg;               // core SVG classes
using Aspose.Svg.Dom;           // Document, DOMEventHandler, etc.

class Program
{
    static void Main()
    {
        // 1. Load an SVG that contains a media element (audio/video).
        //    For the demo we assume a file "sample.svg" with <audio> inside.
        Document doc = new Document("sample.svg");

        // 2. Subscribe to the OnPlaying event.
        doc.OnPlaying += Doc_OnPlaying;

        // 3. (Optional) Trigger playback – Aspose.SVG does not render media,
        //    but the event can be raised manually for demonstration.
        //    Here we raise it to show the handler works.
        //    In a real scenario the event is fired automatically when the
        //    media element starts playing in a browser or a player that uses
        //    the DOM.
        doc.OnPlaying?.Invoke(doc, EventArgs.Empty);

        // 4. Save the (unchanged) document if needed.
        doc.Save("output.svg");
    }

    // Event handler that matches DOMEventHandler signature.
    private static void Doc_OnPlaying(object sender, EventArgs e)
    {
        Console.WriteLine("OnPlaying event fired – media started.");
    }
}
