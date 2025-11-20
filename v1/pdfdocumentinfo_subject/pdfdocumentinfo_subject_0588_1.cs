using System;
using Aspose.Svg;
using Aspose.Svg.Rendering.Pdf;

class Program
{
    static void Main()
    {
        // 1. Load the source SVG.
        var svgDoc = new SvgDocument("input.svg");

        // 2. Create a PdfDocumentInfo object and set the Subject.
        var pdfInfo = new PdfDocumentInfo
        {
            Subject = "Quarter‑1 sales analysis"
        };

        // 3. Prepare PDF rendering options and attach the document info.
        var pdfOptions = new PdfOptions
        {
            // The PdfOptions class exposes a DocumentInfo property that
            // receives the PdfDocumentInfo instance (this is the standard way
            // to pass metadata to the PDF writer).
            DocumentInfo = pdfInfo
        };

        // 4. Render the SVG to a PDF file – the Subject will be stored in the
        //    resulting PDF’s metadata.
        svgDoc.Save("output.pdf", pdfOptions);

        Console.WriteLine("PDF created with Subject metadata.");
    }
}
