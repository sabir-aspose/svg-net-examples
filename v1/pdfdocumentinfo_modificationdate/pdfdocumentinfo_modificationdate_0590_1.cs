using System;
using Aspose.Svg;
using Aspose.Svg.Rendering.Pdf;

class Program
{
    static void Main()
    {
        // 1. Load an SVG document
        var svg = new SvgDocument(@"input.svg");

        // 2. Create a PDF renderer
        var pdfRenderer = new PdfRenderer();

        // 3. Prepare PDF document information
        var info = new PdfDocumentInfo
        {
            Title            = "Sample PDF from SVG",
            Author           = "John Doe",
            CreationDate     = DateTime.UtcNow.AddDays(-1),   // optional
            ModificationDate = DateTime.UtcNow               // <-- the property we are demonstrating
        };

        // 4. Attach the info to the renderer
        pdfRenderer.DocumentInfo = info;

        // 5. Render the SVG to a PDF file
        pdfRenderer.Render(svg, @"output.pdf");
    }
}
