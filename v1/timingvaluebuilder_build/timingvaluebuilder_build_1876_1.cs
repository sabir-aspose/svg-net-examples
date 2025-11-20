using System;
using Aspose.Svg.Builder;          // TimingValueBuilder lives here

class Program
{
    static void Main()
    {
        // Build a timing value that:
        //   – starts at a specific wall‑clock time,
        //   – is offset by 2 seconds,
        //   – repeats 3 times with a 1‑second pause between repeats.
        var timing = new TimingValueBuilder()
                         .AddWallclock(new DateTime(2025, 12, 01, 10, 30, 00)) // 10:30 AM UTC
                         .AddOffset(TimeSpan.FromSeconds(2))                 // +2 s
                         .AddRepeat("indefinite", 3, TimeSpan.FromSeconds(1)) // 3 repeats, 1 s pause
                         .Build();                                            // ← final string

        Console.WriteLine($"SVG animation begin attribute: {timing}");
        // Example output:
        // SVG animation begin attribute: wallclock(2025-12-01T10:30:00Z)+2s;repeat(3 1s)
    }
}
