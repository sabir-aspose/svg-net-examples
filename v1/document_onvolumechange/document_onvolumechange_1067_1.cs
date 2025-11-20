using System;
using Aspose.Svg.Dom;          // contains Document and DOMEventHandler

class Program
{
    static void Main()
    {
        // 1. Load an SVG document (any SVG that contains an <audio> or <video> element)
        var doc = new Document("sample-with-media.svg");

        // 2. Subscribe to the OnVolumeChange event
        doc.OnVolumeChange += Document_OnVolumeChange;

        // 3. (Optional) Do something that may cause the volume to change.
        //    In a real scenario the SVG renderer or a script inside the SVG
        //    would change the volume and the event would fire automatically.
        //    Here we just keep the program alive to illustrate the subscription.
        Console.WriteLine("Handler attached – press any key to exit.");
        Console.ReadKey();
    }

    // 4. Event‑handler that matches the DOMEventHandler delegate
    private static void Document_OnVolumeChange(object sender, EventArgs e)
    {
        // The sender is the Document that raised the event.
        // You can inspect the SVG DOM here if needed.
        Console.WriteLine("Volume change detected in the SVG document.");
    }
}
