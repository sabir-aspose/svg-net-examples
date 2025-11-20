using System;
using Aspose.Svg;                 // Core Aspose.SVG namespace
using Aspose.Svg.Builder;        // Contains FilterValueListBuilder

class Program
{
    static void Main()
    {
        // Create a builder and chain several filter functions
        string filter = new FilterValueListBuilder()
                            .Blur(4)                // blur(4px)
                            .Brightness(1.3)        // brightness(1.3)
                            .Saturate(150)          // saturate(150%)
                            .DropShadow(2, 2, 5)   // drop-shadow(2px 2px 5px)
                            .Build();               // produce the final string

        // The resulting filter string can be applied to an SVG element
        Console.WriteLine($"filter=\"{filter}\"");
        // Output: filter="blur(4px) brightness(1.3) saturate(150%) drop-shadow(2px 2px 5px)"
    }
}
