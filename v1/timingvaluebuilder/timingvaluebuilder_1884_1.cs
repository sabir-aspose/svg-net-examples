using System;
using Aspose.Svg;                 // Core namespace
using Aspose.Svg.Builder;        // TimingValueBuilder lives here

class Program
{
    static void Main()
    {
        // 1️⃣ Create a new builder
        var timing = new TimingValueBuilder();

        // 2️⃣ Add a 2‑second offset from the start of the document
        timing.AddOffset(TimeSpan.FromSeconds(2))

               // 3️⃣ Repeat the animation 3 times, each repeat starting 0.5 s after the previous one
               .AddRepeat("repeat", 3, TimeSpan.FromMilliseconds(500))

               // 4️⃣ Synchronize the start with the end of another element (id="rect1")
               .AddSyncbase("rect1", "end", TimeSpan.FromSeconds(0));

        // 5️⃣ Build the final timing string
        string beginValue = timing.Build();   // e.g. "2s; repeat 3 0.5s; rect1.end"

        // 6️⃣ Use the value in an SVG animation (illustrative – actual SVG creation omitted)
        Console.WriteLine($"begin=\"{beginValue}\"");
    }
}
