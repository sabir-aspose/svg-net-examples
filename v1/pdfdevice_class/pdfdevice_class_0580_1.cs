using System.Drawing;                 // for Color
using Aspose.Svg;
using Aspose.Svg.Rendering.Pdf;       // PdfDevice, PdfRenderingOptions

class Program
{
    static void Main()
    {
        // 1. Load the SVG file
        var svg = new SvgDocument("sample.svg");

        // 2. Prepare PDF‑specific options (optional)
        var pdfOptions = new PdfRenderingOptions
        {
            BackgroundColor = Color.White          // fill each page with white
            // other options such as Encryption, FormFieldBehaviour … can be set here
        };

        // 3. Create the PDF device – the constructor that takes options + output file name
        using var pdfDevice = new PdfDevice(pdfOptions, "sample.pdf");

        // 4. Render the SVG into the PDF document
        svg.Render(pdfDevice);
    }
}
