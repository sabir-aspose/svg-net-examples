using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create a MaskBuilder
        var maskBuilder = new MaskBuilder();

        // 2. Identify the mask source element (by its id in the SVG document)
        maskBuilder.MaskSourceId("myMaskElement");

        // 3. Use a geometry box without clipping.
        //    Choose the appropriate enum value – here we use GeometryBox.ContentBox as an example.
        maskBuilder.GeometryBoxNoclip(GeometryBox.ContentBox);

        // 4. (Optional) Set the mask position – 0 % horizontally, 0 % vertically.
        maskBuilder.Position(0, 0, LengthType.Px);

        // 5. Build the CSS‑compatible mask string.
        string maskCss = maskBuilder.Build();

        // 6. Apply the mask to an SVG element (example: a rectangle).
        var svgDoc = new SvgDocument("input.svg");
        var rect = svgDoc.RootElement.GetElementById<SvgRectElement>("myRect");
        rect.Style["mask"] = maskCss;   // CSS mask property

        // 7. Save the modified SVG.
        svgDoc.Save("output.svg");
    }
}
