using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create a mask that uses a <mask> element with id="myMask"
        // and applies the "Intersect" compositing operator.
        string cssMask = new MaskBuilder()
            .MaskSourceId("myMask")                     // id of the <mask> element
            .CompositingOperator(CompositingOperator.Intersect) // set operator
            .Position(0, 0, LengthType.Px)             // optional: position at (0,0)
            .BackgroundSize(100, 100, LengthType.Px)   // optional: size 100 px × 100 px
            .Build();                                   // get the CSS mask string

        Console.WriteLine("mask: " + cssMask);
    }
}
