using System;
using Aspose.Svg.Builder;   // contains ClipPathBuilder and ClipRule

class Program
{
    static void Main()
    {
        // Choose the clipping rule you need
        ClipRule rule = ClipRule.Evenodd;   // or ClipRule.Nonzero

        // Build a simple clip‑path and apply the chosen rule
        var clipBuilder = new ClipPathBuilder()
                              .SetClipRule(rule);   // ClipRule enum is passed here

        // (In a real scenario you would add the clip‑path to an SVG document,
        //  then reference it from a shape – omitted for brevity.)

        Console.WriteLine($"Clip path created with rule: {rule}");
    }
}
