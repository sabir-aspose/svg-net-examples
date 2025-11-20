using System.Drawing;                     // for Color
using Aspose.Svg;
using Aspose.Svg.Rendering.Pdf;           // PdfRenderingOptions base class
using Aspose.Svg.Saving;                  // PdfSaveOptions

class Program
{
    static void Main()
    {
        // 1. Load the SVG file
        var svgDoc = new SVGDocument(@"input.svg");

        // 2. Create PDF‑specific save options (inherits PdfRenderingOptions)
        var pdfOpts = new PdfSaveOptions();

        // 3. Configure rendering options
        pdfOpts.BackgroundColor = Color.White;   // fill page background
        pdfOpts.JpegQuality      = 80;           // lower JPEG quality → smaller file
        pdfOpts.IsTaggedPdf      = true;         // produce a tagged PDF for accessibility

        // (optional) set document metadata
        pdfOpts.DocumentInfo.Title = "Sample PDF";
        pdfOpts.DocumentInfo.Author = "Aspose.Svg Demo";

        // 4. Save the SVG as PDF using the configured options
        svgDoc.Save(@"output.pdf", pdfOpts);
    }
}
