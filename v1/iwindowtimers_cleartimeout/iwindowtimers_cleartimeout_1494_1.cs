using System;
using Aspose.Svg;
using Aspose.Svg.Window;

class Program
{
    static void Main()
    {
        // Create a window‑like environment that implements IWindowTimers
        IWindowTimers timers = new Window();   // Window implements IWindowTimers

        // Schedule a callback to run after 5 seconds
        int handle = timers.SetTimeout(
            handler: new Action(() => Console.WriteLine("Timeout fired!")),
            timeout: 5000);   // milliseconds

        Console.WriteLine("Timeout scheduled, handle = " + handle);

        // Cancel the timeout before it fires (e.g., after 2 seconds)
        System.Threading.Thread.Sleep(2000);
        timers.ClearTimeout(handle);
        Console.WriteLine("Timeout cleared before execution.");

        // Keep the process alive a little longer to prove the callback never runs
        System.Threading.Thread.Sleep(4000);
    }
}
