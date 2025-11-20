using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Rendering;
using Aspose.Svg.Rendering.Pdf;

class SvgToPdfDemo
{
    static void Main()
    {
        // 1️⃣ Load the SVG file
        var svgPath = "sample.svg";
        var svgDocument = new SvgDocument(svgPath);   // SvgDocument ctor is part of Aspose.Svg

        // 2️⃣ Prepare PDF‑specific options (optional)
        var pdfOptions = new PdfRenderingOptions();
        // Example: set document metadata
        pdfOptions.DocumentInfo = new PdfDocumentInfo
        {
            Title = "Converted SVG",
            Author = Environment.UserName
        };

        // 3️⃣ Create the PDF device – here we write directly to a file
        var pdfPath = "output.pdf";
        using var pdfDevice = new PdfDevice(pdfOptions, pdfPath);

        // 4️⃣ Render the SVG into the PDF device
        using var renderer = new Renderer();          // default ctor is documented
        renderer.Render(svgDocument, pdfDevice);      // performs the conversion

        Console.WriteLine($"SVG has been rendered to '{pdfPath}'.");
    }
}
