using System.Drawing;                     // for Color
using Aspose.Svg;                         // SvgDocument
using Aspose.Svg.Rendering.Pdf;           // PdfDevice, PdfRenderingOptions

class Program
{
    static void Main()
    {
        // 1. Load the SVG you want to convert
        var svg = new SvgDocument();
        svg.Load("sample.svg");

        // 2. Create and configure rendering options
        var pdfOpts = new PdfRenderingOptions
        {
            // Fill every PDF page with white (default is transparent)
            BackgroundColor = Color.White,

            // Create a tagged PDF – useful for accessibility
            IsTaggedPdf = true,

            // Example of changing the internal image resolution (dots per inch)
            // HorizontalResolution = 300;   // uncomment if needed
        };

        // 3. Create a PDF device that writes to a file, passing the options
        using var pdfDevice = new PdfDevice(pdfOpts, "sample.pdf");

        // 4. Render the SVG onto the PDF device
        svg.Render(pdfDevice);

        // 5. Flush and close the device (handled by the using‑statement)
        System.Console.WriteLine("PDF created successfully.");
    }
}
