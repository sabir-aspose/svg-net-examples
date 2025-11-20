using System;
using Aspose.Svg;
using Aspose.Svg.Rendering.Pdf;   // namespace that contains PdfDocumentInfo

class Program
{
    static void Main()
    {
        // Load an SVG file
        var svgDocument = new SVGDocument("input.svg");

        // Create a PDF‑specific info object and fill the metadata
        var pdfInfo = new PdfDocumentInfo
        {
            Title        = "Sample SVG → PDF",
            Author       = "John Doe",
            CreationDate = DateTime.UtcNow,          // <-- set the creation date (UTC)
            ModificationDate = DateTime.UtcNow      // optional, also UTC
        };

        // Render the SVG to a PDF file, passing the info object
        using (var pdfDevice = new PdfDevice("output.pdf", pdfInfo))
        {
            svgDocument.Render(pdfDevice);
        }

        Console.WriteLine("PDF created with CreationDate = " + pdfInfo.CreationDate);
    }
}
