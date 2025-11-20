using System.IO;
using Aspose.Svg;
using Aspose.Svg.Rendering.Pdf;

class Program
{
    static void Main()
    {
        // 1. Load the SVG document
        var svgDoc = new SVGDocument(@"input.svg");

        // 2. Create PDF rendering options and lower the JPEG quality to 70
        var pdfOptions = new PdfRenderingOptions();
        pdfOptions.JpegQuality = 70;          // 0‑100, default = 95

        // 3. Prepare an output stream for the PDF file
        using (var outStream = new FileStream(@"output.pdf", FileMode.Create))
        {
            // 4. Create a PDF device that uses the options above
            var pdfDevice = new PdfDevice(outStream, pdfOptions);

            // 5. Render the SVG into the PDF device
            svgDoc.Render(pdfDevice);
        }
    }
}
