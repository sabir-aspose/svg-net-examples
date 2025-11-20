using System;
using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Drawing;   // for the StrokeLineCap enum

class Program
{
    static void Main()
    {
        // Create a new SVG document builder
        var docBuilder = new SvgDocumentBuilder();

        // Add a simple line (a <path> element) and configure its stroke
        docBuilder.Path("M 20 20 L 180 20")          // move to (20,20) then line to (180,20)
                  .Stroke(Color.Blue)               // set stroke colour
                  .StrokeWidth(8)                    // 8 px wide stroke
                  .StrokeLineCap(StrokeLineCap.Round); // ← set the line‑cap style

        // Save the SVG to a file
        using (var svg = docBuilder.Build())
        {
            svg.Save("LineWithRoundCap.svg");
        }

        Console.WriteLine("SVG created.");
    }
}
