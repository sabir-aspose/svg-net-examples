using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Create a new SVG document (empty or later you can load one from a file/stream)
        Document svgDoc = new Document();

        // Subscribe to the OnCanPlayThrough event
        svgDoc.OnCanPlayThrough += OnCanPlayThroughHandler;

        // (Optional) Load an existing SVG file – the event will be raised
        // when the document is parsed and any media element becomes ready.
        // svgDoc.Load("sample.svg");   // Load method is part of Document in the library

        // Keep the console open so we can see the output if the event fires.
        Console.WriteLine("Press any key to exit...");
        Console.ReadKey();
    }

    // Event handler that matches the DOMEventHandler delegate signature
    private static void OnCanPlayThroughHandler(object sender, DOMEventArgs e)
    {
        Console.WriteLine("OnCanPlayThrough event fired – the SVG can play through without buffering.");
    }
}
