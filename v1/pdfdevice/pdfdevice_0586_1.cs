using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Rendering.Pdf;

class SvgToPdf
{
    static void Main()
    {
        // 1. Load the SVG file
        var svg = new SvgDocument("sample.svg");

        // 2. Prepare rendering options (optional)
        var pdfOptions = new PdfRenderingOptions
        {
            BackgroundColor = System.Drawing.Color.White,
            // Example of setting document‑level info
            DocumentInfo = { Title = "Sample PDF", Author = "John Doe" }
        };

        // 3. Create a PdfDevice that writes to a file
        using (var pdfDevice = new PdfDevice(pdfOptions, "sample.pdf"))
        {
            // 4. Render the SVG into the PDF device
            svg.Render(pdfDevice);
        }

        Console.WriteLine("SVG has been converted to PDF.");
    }
}
