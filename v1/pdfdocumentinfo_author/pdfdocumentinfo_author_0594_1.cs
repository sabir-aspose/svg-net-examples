using System;
using Aspose.Svg;                         // SVG loading API
using Aspose.Svg.Rendering.Pdf;           // PdfDocumentInfo and PDF options

class Program
{
    static void Main()
    {
        // 1. Load the source SVG file
        var svgDocument = new SvgDocument("input.svg");

        // 2. Create PDF rendering options
        var pdfOptions = new PdfOptions();

        // 3. Set the author metadata for the output PDF
        pdfOptions.DocumentInfo.Author = "John Doe";

        // (optional) you can also set other metadata, e.g. Title, Creator, etc.
        // pdfOptions.DocumentInfo.Title = "Sample SVG → PDF";

        // 4. Render the SVG to a PDF file
        svgDocument.Save("output.pdf", pdfOptions);
    }
}
