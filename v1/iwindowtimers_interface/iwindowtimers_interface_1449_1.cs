using System;
using System.Threading;
using Aspose.Svg;
using Aspose.Svg.Window;

class Program
{
    static void Main()
    {
        // The window object that implements IWindowTimers is obtained from a
        // rendering context (e.g., SvgDocument). For the purpose of this demo
        // we create a dummy window that implements the interface.
        IWindowTimers timers = new DummyWindowTimers();

        // 1️⃣ Run a one‑off callback after 1 second.
        int timeoutHandle = timers.SetTimeout(
            handler: new Action(() => Console.WriteLine("Timeout fired!")),
            timeout: 1000);

        // 2️⃣ Run a repeated callback every 500 ms.
        int intervalHandle = timers.SetInterval(
            handler: new Action(() => Console.WriteLine($"Interval tick at {DateTime.Now:T}")),
            timeout: 500);

        // Let the timers run for a few seconds.
        Thread.Sleep(3000);

        // 3️⃣ Cancel the interval (the timeout already fired).
        timers.ClearInterval(intervalHandle);
        Console.WriteLine("Interval cleared.");

        // Keep the console open.
        Console.ReadKey();
    }
}

/* --------------------------------------------------------------
   Simple implementation of IWindowTimers for demonstration only.
   In real code you obtain the window from Aspose.Svg rendering
   (e.g., SvgDocument.CreateWindow()) which already implements the
   interface.
   -------------------------------------------------------------- */
class DummyWindowTimers : IWindowTimers
{
    private int _nextHandle = 1;
    private readonly System.Collections.Generic.Dictionary<int, Timer> _timers
        = new System.Collections.Generic.Dictionary<int, Timer>();

    public int SetTimeout(object handler, int timeout, params object[] args)
    {
        return Schedule(handler, timeout, false);
    }

    public int SetInterval(object handler, int timeout, params object[] args)
    {
        return Schedule(handler, timeout, true);
    }

    public void ClearTimeout(int handle) => Clear(handle);
    public void ClearInterval(int handle) => Clear(handle);

    private int Schedule(object handler, int timeout, bool repeat)
    {
        int handle = _nextHandle++;
        TimerCallback callback = _ => ((Delegate)handler).DynamicInvoke(args: null);
        Timer timer = new Timer(callback, null, timeout, repeat ? timeout : Timeout.Infinite);
        _timers[handle] = timer;
        return handle;
    }

    private void Clear(int handle)
    {
        if (_timers.TryGetValue(handle, out var timer))
        {
            timer.Dispose();
            _timers.Remove(handle);
        }
    }
}
