using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Rendering.Pdf;          // PdfDevice, PdfRenderingOptions
using Aspose.Svg.Rendering;             // GraphicContext (base class)

class Program
{
    static void Main()
    {
        // 1. Create a PDF rendering device that writes to a file.
        var pdfOptions = new PdfRenderingOptions();          // default options
        using var pdfDevice = new PdfDevice("output.pdf", pdfOptions);

        // 2. Create a fresh graphics context for the PDF device.
        var pdfGc = new PdfGraphicContext();                 // <-- default ctor

        // 3. Adjust a few graphics‑state properties (all are declared in the base class).
        pdfGc.FontSize = 12;                                 // set default text size
        pdfGc.CharacterSpacing = 0.5f;                       // extra spacing between characters

        // 4. (Optional) push the context onto the device’s stack if you plan to
        //    temporarily change it later.  Here we just demonstrate the call.
        pdfDevice.SaveGraphicContext();                      // copies current context

        // 5. Load an SVG document and render it to the PDF device.
        var svgDoc = new SVGDocument("sample.svg");
        svgDoc.Render(pdfDevice, pdfGc);                     // Render uses the supplied context

        // 6. Dispose – the PdfDevice writes the file when disposed.
    }
}
