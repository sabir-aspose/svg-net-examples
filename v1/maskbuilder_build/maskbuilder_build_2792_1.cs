using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create a mask builder and configure a few properties
        var maskBuilder = new MaskBuilder()
            .MaskSourceId("myMask")                     // id of the <mask> element
            .Position(10, 20, LengthType.Px)           // left‑top offset
            .BackgroundSize(100, 100, LengthType.Px)   // width‑height of the mask
            .RepeatStyle(RepeatStyle.NoRepeat)         // how the mask repeats
            .CompositingOperator(CompositingOperator.SourceOver);

        // Get the CSS mask value
        string maskCss = maskBuilder.Build();

        // Output – you could now assign this string to an element’s style:
        Console.WriteLine("mask: " + maskCss);
        // Example result: mask: url(#myMask) 10px 20px / 100px 100px no-repeat source-over;
    }
}
