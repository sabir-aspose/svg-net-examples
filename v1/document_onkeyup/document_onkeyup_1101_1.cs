using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Events;

class Program
{
    static void Main()
    {
        // Create an empty SVG document (or load one with new Document("file.svg"))
        Document doc = new Document();

        // Subscribe to the OnKeyUp event
        doc.OnKeyUp += Document_OnKeyUp;

        // The document must be rendered or displayed in a UI that can receive keyboard input.
        // For this minimal example we just keep the console alive.
        Console.WriteLine("Press any key in the SVG viewer, then release it...");
        Console.ReadLine();   // keep the program running
    }

    // Event handler that matches the DOMEventHandler delegate
    private static void Document_OnKeyUp(object sender, DOMEventArgs e)
    {
        // The event args are a KeyboardEvent for key‑related events
        if (e is KeyboardEvent ke)
        {
            Console.WriteLine($"Key released: {ke.Key}");
        }
        else
        {
            Console.WriteLine("OnKeyUp fired, but event is not a KeyboardEvent.");
        }
    }
}
