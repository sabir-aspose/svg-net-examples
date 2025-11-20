using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Create an empty SVG document
        Document doc = new Document();

        // Subscribe to the OnError event
        doc.OnError += Document_OnError;

        // Attempt to load an SVG file that may contain errors.
        // When a parsing error occurs, the handler above will be invoked.
        // (Replace "sample.svg" with the path to your SVG file.)
        doc.Load("sample.svg");
    }

    // Event handler that receives DOM error information
    private static void Document_OnError(object sender, DOMEventArgs e)
    {
        // e.Message contains a description of the error
        Console.WriteLine($"SVG parsing error: {e.Message}");
    }
}
