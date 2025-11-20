using System;
using Aspose.Svg;
using Aspose.Svg.Builder;          // contains the builder extensions
using Aspose.Svg.Drawing;         // for the FillRule enum

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document builder
        var docBuilder = new SvgDocumentBuilder();

        // 2. Add a <path> element (the builder implements the required interfaces)
        docBuilder.AddPath(path =>
        {
            // Define the geometry of the path
            path.D("M10,10 L100,10 L100,100 L10,100 Z " +   // outer square
                    "M30,30 L80,30 L80,80 L30,80 Z");      // inner square (hole)

            // 3. Set the fill‑rule – here we use EvenOdd so the inner square becomes a hole
            path.FillRule(FillRule.EvenOdd);

            // Optional: give the shape a fill colour so the effect is visible
            path.Fill(Color.Red);
        });

        // 4. Save the SVG file
        docBuilder.Save("filled‑rule‑example.svg");
    }
}
