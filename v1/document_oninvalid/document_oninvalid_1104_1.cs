using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // An intentionally malformed SVG (missing closing tag for <svg>)
        string brokenSvg = @"<svg width='100' height='100'><rect x='10' y='10' width='80' height='80' fill='red'>";

        // Create a Document from the string
        Document doc = new Document(brokenSvg);

        // Subscribe to the OnInvalid event
        doc.OnInvalid += Document_OnInvalid;

        // Force parsing – the event will fire if the document is invalid
        // (Parsing happens automatically when the Document is created,
        //  but calling any method that accesses the DOM guarantees the parser runs.)
        Console.WriteLine($"Root element: {doc.DocumentElement?.TagName}");
    }

    // Event handler that will be invoked when the document is invalid
    private static void Document_OnInvalid(object sender, EventArgs e)
    {
        // In a real scenario you can inspect the event arguments for details.
        // Here we simply write a message to the console.
        Console.WriteLine("Document is invalid – OnInvalid event triggered.");
    }
}
