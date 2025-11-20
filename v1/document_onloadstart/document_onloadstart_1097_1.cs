using System;
using Aspose.Svg.Dom;          // contains Document, SVGDocument, DOMEventHandler

class Program
{
    static void Main()
    {
        // Create an empty SVG document instance.
        var doc = new SVGDocument();

        // Subscribe to the OnLoadStart event.
        doc.OnLoadStart += Doc_OnLoadStart;

        // Start asynchronous loading of an external SVG file.
        // (Navigate triggers the OnLoadStart event before the actual load begins.)
        doc.Navigate("sample.svg");

        // Keep the console alive long enough for the async load to finish.
        Console.WriteLine("Press any key to exit...");
        Console.ReadKey();
    }

    // Event handler that matches the DOMEventHandler delegate signature.
    private static void Doc_OnLoadStart(object sender, DOMEventArgs e)
    {
        Console.WriteLine("SVG loading has started.");
        // You can inspect 'e' or the sender (the Document) here if needed.
    }
}
