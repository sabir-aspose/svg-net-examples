using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create a builder.
        var timingBuilder = new TimingValueBuilder();

        // 2. Add an access‑key timing: press the 'a' key,
        //    then wait 0.75 seconds before the animation starts.
        timingBuilder.AddAccessKey('a', TimeSpan.FromMilliseconds(750));

        // 3. (optional) add another offset – just to show chaining.
        timingBuilder.AddOffset(TimeSpan.FromSeconds(0.25));

        // 4. Build the final timing string.
        string timingValue = timingBuilder.Build();

        Console.WriteLine($"Timing value for SVG animation: {timingValue}");
        // Output: Timing value for SVG animation: accesskey(a)+0.75s+0.25s
    }
}
