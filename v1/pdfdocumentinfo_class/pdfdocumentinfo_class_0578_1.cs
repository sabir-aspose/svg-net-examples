using System;
using Aspose.Svg;
using Aspose.Svg.Rendering.Pdf;

class Program
{
    static void Main()
    {
        // 1. Load the source SVG
        var svgDocument = new SvgDocument("input.svg");

        // 2. Create PDF rendering options
        var pdfOptions = new PdfRenderingOptions();

        // 3. Fill the PDF metadata
        pdfOptions.DocumentInfo.Title          = "Sample SVG → PDF";
        pdfOptions.DocumentInfo.Author         = "John Doe";
        pdfOptions.DocumentInfo.Subject        = "Demo of PdfDocumentInfo";
        pdfOptions.DocumentInfo.Keywords       = "Aspose.SVG, PDF, metadata";
        pdfOptions.DocumentInfo.Creator        = "Aspose.SVG for .NET";
        pdfOptions.DocumentInfo.Producer       = "Aspose.SVG PDF Converter";
        pdfOptions.DocumentInfo.CreationDate   = DateTime.UtcNow;
        pdfOptions.DocumentInfo.ModificationDate = DateTime.UtcNow;

        // 4. Render the SVG to a PDF file using the options above
        svgDocument.RenderToPdf("output.pdf", pdfOptions);
    }
}
