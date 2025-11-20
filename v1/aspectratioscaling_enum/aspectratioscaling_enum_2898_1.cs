using System;
using Aspose.Svg;
using Aspose.Svg.Saving;
using Aspose.Svg.Builder;   // contains AspectRatioScaling

class Program
{
    static void Main()
    {
        // 1. Create a new empty SVG document
        var doc = new SvgDocument();

        // 2. Set the viewport size (width × height)
        doc.Width = new SvgLength(200, LengthUnit.Px);
        doc.Height = new SvgLength(100, LengthUnit.Px);

        // 3. Choose the scaling behavior.
        //    Here we want the graphic to *fill* the viewport (slice).
        doc.PreserveAspectRatio = new PreserveAspectRatio
        {
            Align = AspectRatioAlign.XMidYMid,   // centre the graphic
            Scaling = AspectRatioScaling.Slice   // fill the viewport, clipping if necessary
        };

        // 4. Add a simple rectangle so we can see the effect
        var rect = new SvgRectangle
        {
            X = new SvgLength(0, LengthUnit.Px),
            Y = new SvgLength(0, LengthUnit.Px),
            Width = new SvgLength(300, LengthUnit.Px),   // larger than viewport
            Height = new SvgLength(150, LengthUnit.Px),
            Fill = new SvgPaint("orange")
        };
        doc.RootElement.AppendChild(rect);

        // 5. Save the SVG file
        doc.Save("aspect-ratio-slice.svg", new SvgSaveOptions());
        Console.WriteLine("SVG saved.");
    }
}
