using System;
using Aspose.Svg.Builder;   // contains FilterValueListBuilder

class Program
{
    static void Main()
    {
        // 1️⃣ Create the builder and add a hue‑rotate filter of 45 degrees
        var filterBuilder = new FilterValueListBuilder()
                                .HueRotate(45);   // ← adds "hue-rotate(45deg)"

        // 2️⃣ Build the final filter string
        string cssFilter = filterBuilder.Build();   // "hue-rotate(45deg)"

        // 3️⃣ Use the string wherever an SVG element expects a CSS filter value
        Console.WriteLine($"filter: {cssFilter}");
        // Example output:  filter: hue-rotate(45deg)
    }
}
