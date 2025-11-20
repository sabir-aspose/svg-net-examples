using System;
using Aspose.Svg;
using Aspose.Svg.Window;   // contains IWindowEventHandlers and DOMEventHandler

class Program
{
    static void Main()
    {
        // Load an SVG document (any SVG file will do)
        var doc = new SvgDocument("sample.svg");

        // The window object implements IWindowEventHandlers
        var window = doc.Window;

        // Subscribe to the offline event
        window.OnOffline += Window_OnOffline;

        // Keep the application alive so the event can be triggered
        Console.WriteLine("Press ENTER to exit...");
        Console.ReadLine();
    }

    // Event handler that matches the DOMEventHandler delegate
    private static void Window_OnOffline(object sender, EventArgs e)
    {
        Console.WriteLine("The host went offline – SVG cannot load external resources.");
    }
}
