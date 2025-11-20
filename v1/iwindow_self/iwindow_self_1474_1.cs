using System;
using Aspose.Svg;
using Aspose.Svg.Window;   // contains IWindow and related interfaces

class Program
{
    static void Main()
    {
        // 1. Load an SVG document (any valid SVG file)
        var svgDoc = new SvgDocument("sample.svg");

        // 2. Obtain the browsing‑context’s window (IBrowsingContext.Window)
        IWindow window = svgDoc.DefaultView.Window;   // IWindow instance

        // 3. Get the WindowProxy (the “self” reference)
        IWindow self = window.Self;

        // 4. Use the self‑reference – show a modal alert
        self.Alert("Hello from IWindow.Self!");

        // 5. Schedule a simple timeout using the timer API
        int timerId = self.SetTimeout(
            (obj) => Console.WriteLine("Timeout fired via IWindow.Self"), 
            1000);   // 1 second

        // Keep the console alive long enough to see the timeout
        Console.ReadLine();

        // 6. Clean‑up
        self.ClearTimeout(timerId);
        self.Dispose();
    }
}
