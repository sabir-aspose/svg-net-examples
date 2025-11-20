using System;
using Aspose.Svg.Dom;          // contains Document and DOMEventHandler

class Program
{
    static void Main()
    {
        // Load an SVG file (the constructor that takes a path is part of the API)
        Document svgDoc = new Document("sample.svg");

        // Subscribe to the OnMouseOut event
        svgDoc.OnMouseOut += SvgDoc_OnMouseOut;

        // Render or display the document as needed.
        // For this demo we just keep the console alive.
        Console.WriteLine("Move the mouse out of the SVG area to fire the event...");
        Console.ReadLine();   // keep the app running
    }

    // Event handler that matches DOMEventHandler signature
    private static void SvgDoc_OnMouseOut(object sender, DOMEvent e)
    {
        Console.WriteLine("Mouse left the SVG document at coordinates: " +
                          $"({e.ClientX}, {e.ClientY})");
    }
}
