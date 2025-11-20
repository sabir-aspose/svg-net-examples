using System;
using Aspose.Svg;
using Aspose.Svg.Rendering;
using Aspose.Svg.Rendering.Pdf;

class Program
{
    static void Main()
    {
        // Load the SVG document
        var svgDoc = new SvgDocument("input.svg");

        // Create rendering options and adjust CSS processing
        var pdfOptions = new PdfRenderingOptions();
        pdfOptions.Css.MediaType = MediaType.Screen;   // use screen‑media CSS rules

        // Render the SVG to a PDF file using the configured options
        using (var pdfDevice = new PdfDevice("output.pdf", pdfOptions))
        {
            pdfDevice.Render(svgDoc);
        }

        Console.WriteLine("PDF created with CSS media type set to Screen.");
    }
}
