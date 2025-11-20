using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load an SVG file (any valid SVG will do)
        var doc = new Document("sample.svg");

        // Subscribe to the OnSuspend event
        doc.OnSuspend += Doc_OnSuspend;

        // … normally the document would be rendered or manipulated here …
        // For demonstration we manually raise the event (the API provides
        // DispatchEvent, but the method is not listed in the supplied context,
        // so we simply show the subscription).

        Console.WriteLine("SVG document loaded. Waiting for suspend...");
        // Keep the console alive so you can trigger suspend from the UI
        Console.ReadKey();
    }

    // Event handler that matches the DOMEventHandler delegate
    private static void Doc_OnSuspend(object sender, DOMEventArgs e)
    {
        Console.WriteLine("Document has been suspended.");
        // You can place any cleanup or state‑saving logic here.
    }
}
