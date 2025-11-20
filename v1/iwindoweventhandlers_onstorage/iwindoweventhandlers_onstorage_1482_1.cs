using System;
using Aspose.Svg;
using Aspose.Svg.Window;          // IWindowEventHandlers lives here

class Program
{
    static void Main()
    {
        // Load an SVG document (any SVG will do – the document provides a Window object)
        var doc = new SvgDocument("sample.svg");

        // The Window object implements IWindowEventHandlers
        IWindowEventHandlers window = doc.Window;

        // Subscribe to the storage event
        window.OnStorage += (sender, e) =>
        {
            Console.WriteLine("Storage event fired!");
            // e contains the DOM event data (key, oldValue, newValue, etc.)
        };

        // Trigger a storage change – this is just illustrative;
        // in a real scenario the SVG script would modify localStorage/sessionStorage.
        doc.ExecuteScript("localStorage.setItem('myKey', 'myValue');");

        // Keep the console open long enough to see the message
        Console.ReadKey();
    }
}
