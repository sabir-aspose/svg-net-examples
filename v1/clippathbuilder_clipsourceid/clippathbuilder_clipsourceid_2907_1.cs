using System;
using Aspose.Svg;
using Aspose.Svg.Builder;   // contains ClipPathBuilder

class Program
{
    static void Main()
    {
        // 1. Create a ClipPathBuilder
        ClipPathBuilder builder = new ClipPathBuilder();

        // 2. Tell it to use an external clip‑path whose id is "myClip"
        builder.ClipSourceId("myClip");

        // 3. Build the CSS value
        string cssClipPath = builder.Build();

        // 4. Show the result (normally you would assign this to an element's style)
        Console.WriteLine($"clip-path: {cssClipPath};");
        // Expected output: clip-path: url(#myClip);
    }
}
