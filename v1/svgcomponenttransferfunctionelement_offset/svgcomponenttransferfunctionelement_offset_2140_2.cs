using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new Document();

        // 2. Build a filter that contains a component‑transfer primitive
        var filterBuilder = doc.RootElement
            .AddFilter()                     // <filter>
            .AddFeComponentTransfer()        // <feComponentTransfer>
            .AddFeFuncR()                     // <feFuncR> (the builder implements ITransferFunctionAttributeSetter)
            .Offset(0.3)                      // sets offset="0.3"
            .Slope(1.0)                       // optional – sets slope="1"
            .End();                           // finishes <feFuncR>

        // 3. Apply the filter to a rectangle so we can see the effect
        doc.RootElement
            .AddRect()
            .X(10).Y(10).Width(200).Height(100)
            .Fill("red")
            .Filter(filterBuilder.ElementId); // reference the filter by its generated id

        // 4. Save the SVG
        doc.Save("ComponentTransferOffset.svg");
    }
}
