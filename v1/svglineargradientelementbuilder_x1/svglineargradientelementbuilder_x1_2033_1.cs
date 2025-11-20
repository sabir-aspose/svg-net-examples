using System;
using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Dom;
using Aspose.Svg.Saving;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new SvgDocument();

        // 2. Build a <linearGradient> element
        var gradientBuilder = new SVGLinearGradientElementBuilder()
            .X1(0, LengthType.Px)      // start at x = 0 px
            .X2(200, LengthType.Px)    // end at x = 200 px
            .Y1(0, LengthType.Px)      // (optional) start y
            .Y2(0, LengthType.Px)      // (optional) end y
            .AddStop(0,   "red")       // 0 % → red
            .AddStop(1.0, "blue");     // 100 % → blue

        // 3. Append the gradient to <defs>
        var defs = doc.RootElement.AppendChild<SvgDefsElement>();
        defs.AppendChild(gradientBuilder.Build());

        // 4. Use the gradient to fill a rectangle
        var rect = new SVGRectElementBuilder()
            .X(10).Y(10).Width(180).Height(80)
            .Fill("url(#" + gradientBuilder.Id + ")")
            .Build();

        doc.RootElement.AppendChild(rect);

        // 5. Save the SVG file
        doc.Save("LinearGradientExample.svg", new SvgSaveOptions());
    }
}
