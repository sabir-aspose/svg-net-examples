using System;
using Aspose.Svg;
using Aspose.Svg.DataTypes;

class Program
{
    static void Main()
    {
        // Create a new preserve‑aspect‑ratio object
        SVGPreserveAspectRatio par = new SVGPreserveAspectRatio();

        // Align = xMidYMax  (horizontal centre, vertical bottom)
        par.Align = SVGPreserveAspectRatio.SVG_PRESERVEASPECTRATIO_XMIDYMAX;

        // Optional: choose the meet‑or‑slice rule (default is Meet)
        par.MeetOrSlice = SVGPreserveAspectRatio.SVG_MEETORSLICE_MEET;

        // Show the resulting string – this is what would appear in the SVG markup
        Console.WriteLine("preserveAspectRatio = " + par.ToString());

        // -------------------------------------------------
        // If you have an existing SVG document you can apply it
        // (the following lines assume a typical Aspose.SVG API)
        // -------------------------------------------------
        // var doc = new SVGDocument("input.svg");
        // doc.RootElement.PreserveAspectRatio = par;
        // doc.Save("output.svg");
    }
}
