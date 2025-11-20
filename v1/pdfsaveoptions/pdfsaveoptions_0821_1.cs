using System.Drawing;                     // for Color
using Aspose.Svg;                         // core SVG API
using Aspose.Svg.Saving;                  // SaveOptions hierarchy
using Aspose.Svg.Rendering.Pdf;           // PdfSaveOptions

class Program
{
    static void Main()
    {
        // Load an SVG file
        var svg = new SvgDocument();
        svg.Load("input.svg");

        // Create PDF‑specific save options
        var pdfOptions = new PdfSaveOptions
        {
            // Fill the whole PDF page with white (instead of transparent)
            BackgroundColor = Color.White
        };

        // Save the SVG as PDF using the options above
        svg.Save("output.pdf", pdfOptions);
    }
}
