using System;
using Aspose.Svg;
using Aspose.Svg.Filters;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create a builder for <feDisplacementMap>
        var dispBuilder = new SVGFEDisplacementMapElementBuilder()
                             .In2("SourceGraphic")   // second input – the graphic itself
                             .Scale(30);             // displacement amount

        // 2. Build the actual element
        SVGFEDisplacementMapElement dispElement = dispBuilder.Build();

        // 3. Inspect the generated attributes (optional)
        Console.WriteLine($"in2  = {dispElement.In2.AnimVal}");
        Console.WriteLine($"scale = {dispElement.GetAttribute("scale")}");

        // 4. (Typical next step) add dispElement to an <filter> and apply the filter
        //    to a shape – omitted here because only the builder‑related API is shown.
    }
}
