using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Choose the marker position – here we explicitly say “no markers”.
        MarkerPos markerPosition = MarkerPos.None;

        // The enum value would normally be supplied to a builder call that
        // configures marker rendering. For illustration we just print it.
        Console.WriteLine($"Selected marker position: {markerPosition}");

        // Example of how it could be used (the actual builder method name
        // depends on the API you are working with):
        // var line = new PathBuilder()
        //                .MoveTo(10, 10)
        //                .LineTo(200, 10)
        //                .SetMarkerPos(markerPosition)   // <-- hypothetical call
        //                .Build();

        // Since the concrete builder method is not shown in the documentation,
        // the above line is commented out. The important part is that you pass
        // a `MarkerPos` value wherever the builder expects it.
    }
}
