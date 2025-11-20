using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Choose the white‑space handling you need.
        WhiteSpace ws = WhiteSpace.PreWrap;

        // Show how the chosen value could be used in a switch.
        // (In real code you would pass `ws` to a builder method that
        // accepts a WhiteSpace argument – the enum itself is part of the API.)
        string cssValue = ws switch
        {
            WhiteSpace.Normal      => "normal",
            WhiteSpace.Pre         => "pre",
            WhiteSpace.NoWrap      => "nowrap",
            WhiteSpace.PreWrap     => "pre-wrap",
            WhiteSpace.BreakSpaces => "break-spaces",
            WhiteSpace.PreLine     => "pre-line",
            _ => "normal"
        };

        Console.WriteLine($"Selected white‑space mode: {ws}  →  CSS value \"{cssValue}\"");
    }
}
