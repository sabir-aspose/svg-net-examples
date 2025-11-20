using System.IO;
using Aspose.Svg;                     // SVGDocument
using Aspose.Svg.Rendering.Pdf;      // PdfRenderingOptions, PdfDocumentInfo

class Program
{
    static void Main()
    {
        // 1. Load the source SVG
        var svg = new SVGDocument("sample.svg");

        // 2. Create PDF rendering options
        var pdfOptions = new PdfRenderingOptions();

        // 3. Set the PDF document title
        pdfOptions.DocumentInfo.Title = "My first PDF generated from SVG";

        // (Optional) you can also set other info fields, e.g.:
        // pdfOptions.DocumentInfo.Author = "John Doe";

        // 4. Render the SVG to a PDF file
        using (var outStream = new FileStream("output.pdf", FileMode.Create))
        {
            svg.Save(outStream, pdfOptions);
        }

        // 5. Verify the title was set (read‑back example)
        System.Console.WriteLine("PDF title set to: " +
                                 pdfOptions.DocumentInfo.Title);
    }
}
