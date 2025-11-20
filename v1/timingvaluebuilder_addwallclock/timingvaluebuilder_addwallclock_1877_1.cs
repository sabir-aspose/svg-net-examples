using System;
using Aspose.Svg.Builder;   // TimingValueBuilder lives in this namespace

class Program
{
    static void Main()
    {
        // 1. Create a builder
        var timingBuilder = new TimingValueBuilder();

        // 2. Add a wall‑clock value – 1 January 2026, 09:00 UTC
        DateTime wallclock = new DateTime(2026, 1, 1, 9, 0, 0, DateTimeKind.Utc);
        timingBuilder.AddWallclock(wallclock);

        // 3. Build the final timing string
        string timingValue = timingBuilder.Build();

        // 4. Use the string (for demonstration we just print it)
        Console.WriteLine($"SVG timing value: {timingValue}");
        // Expected output: SVG timing value: 2026-01-01T09:00:00Z
    }
}
