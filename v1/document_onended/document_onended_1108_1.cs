using System;
using Aspose.Svg;
using Aspose.Svg.Rendering.Pdf;

class Program
{
    static void Main()
    {
        // Load an SVG file
        var svgDoc = new Document("sample.svg");

        // (Optional) inspect the root element name
        Console.WriteLine($"Root element: {svgDoc.DocumentElement?.NodeName}");

        // Prepare PDF rendering options
        var pdfInfo = new PdfDocumentInfo
        {
            Title = "Rendered SVG",
            Author = "Aspose.SVG Demo"
        };

        // Render the SVG to a PDF file
        using (var pdfRenderer = new PdfRenderer())
        {
            pdfRenderer.PdfDocumentInfo = pdfInfo;
            pdfRenderer.Render(svgDoc, "output.pdf");
        }

        Console.WriteLine("PDF created successfully.");
    }
}
