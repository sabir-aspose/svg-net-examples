using System;
using Aspose.Svg;
using Aspose.Svg.Window;          // IWindowEventHandlers lives here

class Program
{
    static void Main()
    {
        // Load an SVG document (any valid SVG file)
        var svgDoc = new SVGDocument("sample.svg");

        // Get the window object that implements IWindowEventHandlers
        IWindowEventHandlers window = svgDoc.Window;

        // Subscribe to the OnMessage event
        window.OnMessage += Window_OnMessage;

        // At this point the handler will be called whenever the SVG window
        // receives a message (e.g., from a script that calls postMessage).
        // For a simple demo we just keep the program alive.
        Console.WriteLine("Handler attached – press any key to exit.");
        Console.ReadKey();
    }

    // The delegate signature is DOMEventHandler(object sender, DOMEventArgs e)
    private static void Window_OnMessage(object sender, DOMEventArgs e)
    {
        // The DOMEventArgs contains the raw message data.
        // Here we simply write a diagnostic line.
        Console.WriteLine("OnMessage event fired. Event type: " + e.Type);
    }
}
