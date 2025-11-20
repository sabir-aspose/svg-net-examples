using System.Drawing;                 // for Color
using Aspose.Svg;                     // core SVG API
using Aspose.Svg.Saving;              // PdfSaveOptions lives here

class Program
{
    static void Main()
    {
        // Load an SVG file
        var svg = new SvgDocument("input.svg");

        // Create PDF‑specific save options
        var pdfOptions = new PdfSaveOptions();

        // Example: set a white background for every PDF page
        pdfOptions.BackgroundColor = Color.White;

        // Save the SVG as PDF using the options above
        svg.Save("output.pdf", pdfOptions);
    }
}
