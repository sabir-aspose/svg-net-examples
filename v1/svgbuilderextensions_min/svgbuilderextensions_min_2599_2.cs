using System;
using Aspose.Svg;
using Aspose.Svg.Builder;          // contains the builder extensions

class Program
{
    static void Main()
    {
        // 1️⃣ Create an empty SVG document
        var svgDoc = new SVGDocument();

        // 2️⃣ Build a <rect> element (width=100, height=100, red fill)
        var rectBuilder = svgDoc.Root()
                                .AddRect()
                                .Width(100)
                                .Height(100)
                                .Fill("red");

        // 3️⃣ Add an <animate> element that changes the opacity from 0 → 1
        //    over 5 seconds, but never shorter than 2 seconds.
        rectBuilder.AddAnimate()
                   .AttributeName("opacity")
                   .From("0")
                   .To("1")
                   .Dur(TimeSpan.FromSeconds(5))   // normal duration
                   .Min(TimeSpan.FromSeconds(2));  // <-- the Min call

        // 4️⃣ Save the SVG to a file
        svgDoc.Save("animatedRect.svg");
    }
}
