using System;
using Aspose.Svg;
using Aspose.Svg.Builder;          // contains MaskBuilder, GeometryBox, LengthType, etc.

class Program
{
    static void Main()
    {
        // 1. Create a MaskBuilder
        var maskBuilder = new MaskBuilder();

        // 2. Identify the <mask> element that will be used as the source.
        //    (Assume the mask element in the SVG has id="myMask")
        maskBuilder.MaskSourceId("myMask");

        // 3. Choose the geometry box that defines the area of the mask to use.
        //    GeometryBox is an enum – e.g., GeometryBox.ContentBox, GeometryBox.BorderBox, …
        //    Here we use a placeholder value; replace it with the actual enum member you need.
        maskBuilder.GeometryBox(GeometryBox.ContentBox);

        // 4. (Optional) Position the mask – 0 px from the left/top of the element.
        maskBuilder.Position(0, LengthType.Px);

        // 5. (Optional) Set the size of the mask background.
        maskBuilder.BackgroundSize(100, 100, LengthType.Px);

        // 6. Build the CSS mask property string.
        string cssMask = maskBuilder.Build();

        Console.WriteLine("CSS mask value:");
        Console.WriteLine(cssMask);
    }
}
