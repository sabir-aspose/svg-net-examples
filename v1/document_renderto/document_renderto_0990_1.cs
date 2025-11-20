using System;
using Aspose.Svg;                     // core SVG DOM classes
using Aspose.Svg.Rendering.Pdf;       // PDF device classes

class Program
{
    static void Main()
    {
        // 1. Load an SVG document from file (or stream)
        var svgDoc = new Document("sample.svg");

        // 2. Create a PDF rendering device.
        //    The first argument is the output file name,
        //    the second argument holds optional PDF‑specific options.
        using (var pdfDevice = new PdfDevice("sample.pdf", new PdfRenderingOptions()))
        {
            // (optional) set some PDF metadata
            pdfDevice.DocumentInfo.Title = "Rendered SVG";
            pdfDevice.DocumentInfo.Producer = "Aspose.SVG for .NET";

            // 3. Render the whole SVG document onto the PDF device
            svgDoc.RenderTo(pdfDevice);
        }

        Console.WriteLine("SVG has been rendered to sample.pdf");
    }
}
