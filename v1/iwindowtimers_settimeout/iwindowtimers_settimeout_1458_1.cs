using System;
using Aspose.Svg;
using Aspose.Svg.Window;          // IWindowTimers lives in this namespace

class Program
{
    // The method that will be called after the timeout
    static void OnTimer(object[] args)
    {
        Console.WriteLine("Timer fired! Message: " + args[0]);
    }

    static void Main()
    {
        // Obtain an IWindowTimers implementation.
        // In Aspose.SVG the Window object implements this interface.
        // Here we create a simple SVG document just to get the window.
        var document = new SvgDocument();
        IWindowTimers timers = document.Window;   // Window implements IWindowTimers

        // Schedule the callback to run after 2000 ms (2 seconds)
        int handle = timers.SetTimeout(
            handler: new Action<object[]>(OnTimer), // handler object
            timeout: 2000,                         // milliseconds
            args: new object[] { "Hello from SetTimeout!" } // optional arguments
        );

        // (Optional) you could cancel it before it fires:
        // timers.ClearTimeout(handle);

        // Keep the console alive long enough to see the output
        Console.WriteLine("Waiting for timer…");
        System.Threading.Thread.Sleep(3000);
    }
}
