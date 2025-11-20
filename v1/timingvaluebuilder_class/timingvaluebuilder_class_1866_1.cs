using System;
using Aspose.Svg.Builder;   // TimingValueBuilder lives in this namespace

class Program
{
    static void Main()
    {
        // 1. Create the builder
        var timingBuilder = new TimingValueBuilder();

        // 2. Sync‑base to another element's end, with a 0.5 s offset
        timingBuilder.AddSyncbase(
            id: "rect1",          // element to sync with
            timing: "end",        // use its 'end' timing
            offset: TimeSpan.FromSeconds(0.5));

        // 3. Add an extra 200 ms offset (chaining is supported)
        timingBuilder.AddOffset(TimeSpan.FromMilliseconds(200));

        // 4. If the sync‑base fails, use an indefinite start
        timingBuilder.AddIndefinite();

        // 5. Build the final timing string
        string timingValue = timingBuilder.Build();

        Console.WriteLine($"Generated timing value: {timingValue}");
        // Example output: "rect1.end+0.5s+0.2s;indefinite"
    }
}
