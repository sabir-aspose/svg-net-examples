using System;
using System.Threading;
using Aspose.Svg;
using Aspose.Svg.Window;          // IWindowTimers lives in this namespace

class Program
{
    // Simple handler that will be called repeatedly
    static void OnTick()
    {
        Console.WriteLine($"Tick at {DateTime.Now:HH:mm:ss}");
    }

    static void Main()
    {
        // Assume we have a window (or any object) that implements IWindowTimers.
        // In Aspose.SVG the Window class implements this interface.
        IWindowTimers timers = new Window();   // Window implements IWindowTimers

        // Schedule the handler to run every 1000 ms (1 second)
        int handle = timers.SetInterval(
                        handler: new Action(OnTick), // the callback
                        timeout: 1000);               // interval in ms

        // Let the program run for a few seconds so we can see the ticks
        Thread.Sleep(3500);

        // Stop the recurring timer
        timers.ClearInterval(handle);

        Console.WriteLine("Timer stopped.");
    }
}
