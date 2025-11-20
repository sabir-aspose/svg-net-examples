using System;
using Aspose.Svg;
using Aspose.Svg.Builder;          // contains MaskBuilder, LengthType, RepeatStyle, etc.

class Program
{
    static void Main()
    {
        // 1. Load (or create) an SVG document.
        var doc = new SVGDocument();

        // 2. Add a simple rectangle that we will mask.
        var rect = doc.RootElement.AppendChild(new SVGRectElement(doc));
        rect.X = 0; rect.Y = 0; rect.Width = 200; rect.Height = 200;
        rect.Fill = new SVGPaint("red");

        // 3. Define a mask element (the source of the mask).
        var mask = doc.RootElement.AppendChild(new SVGMaskElement(doc));
        mask.Id = "myMask";

        //   – a white circle inside the mask (visible area)
        var circle = mask.AppendChild(new SVGCircleElement(doc));
        circle.Cx = 100; circle.Cy = 100; circle.R = 80;
        circle.Fill = new SVGPaint("white");

        // 4. Build the CSS mask string using MaskBuilder.
        var maskCss = new MaskBuilder()
            .MaskSourceId("myMask")                 // reference the mask defined above
            .Position(0, 0, LengthType.Px)          // top‑left corner of the mask
            .BackgroundSize(200, 200, LengthType.Px) // size of the mask background
            .RepeatStyle(RepeatStyle.NoRepeat)      // do not repeat the mask
            .Build();                               // → "mask: url(#myMask) 0px 0px / 200px 200px no-repeat;"

        // 5. Apply the generated mask CSS to the rectangle.
        rect.Style = maskCss;

        // 6. Save the result.
        doc.Save("MaskedRectangle.svg");
    }
}
