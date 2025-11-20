using System;
using Aspose.Svg.Builder;   // contains MaskBuilder and related enums

class Program
{
    static void Main()
    {
        // Create a mask that uses the element with id="myMask"
        string maskCss = new MaskBuilder()
            .MaskSourceId("myMask")                     // <mask id="myMask"> … </mask>
            .Position(10, 20, LengthType.Px)           // left:10px; top:20px
            .BackgroundSize(200, 150, LengthType.Px)   // size:200px 150px
            .GeometryBox(GeometryBox.ContentBox)       // use the content box as reference
            .CompositingOperator(CompositingOperator.SourceIn) // blend mode
            .Build();                                   // → final CSS value

        Console.WriteLine($"mask: {maskCss};");
        // Example output:
        // mask: url(#myMask) 10px 20px / 200px 150px content-box source-in;
    }
}
