using System;
using Aspose.Svg;
using Aspose.Svg.Window;          // contains IWindowEventHandlers and DOMEventHandler

class Program
{
    static void Main()
    {
        // Create a window that loads an SVG document.
        // (Any class that implements IWindowEventHandlers can be used – here we use Window.)
        var window = new Window();               // Aspose.Svg.Window.Window

        // Subscribe to the hash‑change event.
        window.OnHashChange += Window_OnHashChange;

        // Simulate a navigation that changes the hash.
        // In a real scenario the SVG script would call: window.location.hash = "section2";
        window.Location.Hash = "section2";

        // Keep the console open so we can see the output.
        Console.ReadLine();
    }

    // Event handler – called when the hash part of the URL changes.
    private static void Window_OnHashChange(DOMEvent ev)
    {
        // The new hash can be read from the window’s Location object.
        var win = (Window)ev.CurrentTarget;   // CurrentTarget is the window that raised the event
        Console.WriteLine($"Hash changed to: {win.Location.Hash}");
    }
}
