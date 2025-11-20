using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg;
using Aspose.Svg.Builder;          // for the Width‑builder extension
using Aspose.Svg.Drawing;          // for LengthType enum

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document
        var doc = new SVGDocument();

        // 2. Add a <foreignObject> element and set its width to 300 px
        //    (the builder’s Width() method writes the width attribute)
        SVGForeignObjectElement foreign = doc.RootElement
            .AppendChild<SVGForeignObjectElement>(b => b.Width(300, LengthType.Px));

        // 3. (Optional) set other required attributes so the element is valid
        foreign.Height.BaseVal.Value = 150;   // height can be set similarly
        foreign.X.BaseVal.Value = 10;
        foreign.Y.BaseVal.Value = 20;

        // 4. Read the width back through the Width property
        SVGAnimatedLength widthAnim = foreign.Width;
        // The base (static) value of the length is stored in BaseVal
        double widthValue = widthAnim.BaseVal.Value;
        Console.WriteLine($"foreignObject width = {widthValue} px");

        // 5. Save the SVG (just to see the result)
        doc.Save("output.svg");
    }
}
