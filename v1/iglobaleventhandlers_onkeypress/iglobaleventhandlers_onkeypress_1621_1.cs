using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load an SVG file (any simple SVG will do)
        var doc = new Document("sample.svg");

        // Subscribe to the global OnKeyPress event
        doc.OnKeyPress += Doc_OnKeyPress;

        // Keep the application alive so you can press keys
        Console.WriteLine("Press any key while the SVG window has focus...");
        Console.ReadLine();   // In a real UI you would render the document
    }

    // Event handler that matches the DOMEventHandler delegate
    private static void Doc_OnKeyPress(object sender, DOMEventArgs e)
    {
        // The DOMEventArgs provides information about the key press.
        // For this minimal demo we just write a message.
        Console.WriteLine("KeyPress event fired on the SVG document.");
    }
}
