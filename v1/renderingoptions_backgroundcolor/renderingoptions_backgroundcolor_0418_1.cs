using System.Drawing;                     // for Color
using Aspose.Svg;                         // core SVG API
using Aspose.Svg.Rendering.Pdf;           // PDF‑specific rendering options

class Program
{
    static void Main()
    {
        // 1. Load the SVG file
        var svgDoc = new SvgDocument("input.svg");

        // 2. Create rendering options for PDF output
        var pdfOptions = new PdfRenderingOptions();

        // 3. Set a non‑transparent background (e.g., white)
        pdfOptions.BackgroundColor = Color.White;

        // 4. Render the SVG to a PDF file using the options above
        //    (the Save overload that accepts RenderingOptions is part of Aspose.SVG)
        svgDoc.Save("output.pdf", pdfOptions);
    }
}
