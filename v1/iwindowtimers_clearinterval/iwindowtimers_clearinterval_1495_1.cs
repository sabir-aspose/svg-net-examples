using System;
using Aspose.Svg;
using Aspose.Svg.Window;

class Program
{
    // Simple handler that will be called repeatedly
    static void Tick(object state)
    {
        Console.WriteLine($"Tick at {DateTime.Now:HH:mm:ss}");
    }

    static void Main()
    {
        // Obtain the window‑timers implementation from the Aspose.SVG runtime
        IWindowTimers timers = SvgWindow.Instance.Timers;

        // Schedule the Tick method to run every 1 second (1000 ms)
        int handle = timers.SetInterval(
            handler: new Action<object>(Tick),   // the callback
            timeout: 1000);                     // interval in milliseconds

        // Let the timer run a few times
        System.Threading.Thread.Sleep(3500);    // ≈ 3 ticks

        // Cancel the repeating timer
        timers.ClearInterval(handle);
        Console.WriteLine("Timer cleared.");

        // Keep the console open for a moment to show that no more ticks appear
        System.Threading.Thread.Sleep(2000);
    }
}
