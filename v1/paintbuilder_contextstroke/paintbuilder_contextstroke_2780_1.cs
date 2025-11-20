using System;
using Aspose.Svg;                 // Core Aspose.SVG namespace
using Aspose.Svg.Builder;        // Contains PaintBuilder

class Program
{
    static void Main()
    {
        // 1️⃣ Create a PaintBuilder and tell it to use the context‑stroke colour
        var paintBuilder = new PaintBuilder()
                               .ContextStroke();   // ← sets paint to “context-stroke”

        // 2️⃣ Build the SVG paint string
        string paintValue = paintBuilder.Build();   // returns "context-stroke"

        // 3️⃣ Use the paint value – for example, assign it to a shape’s stroke attribute
        // (In a real scenario you would have an SvgDocument / SvgElement here.)
        Console.WriteLine($"Stroke paint value to apply: {paintValue}");
        // Output: Stroke paint value to apply: context-stroke
    }
}
