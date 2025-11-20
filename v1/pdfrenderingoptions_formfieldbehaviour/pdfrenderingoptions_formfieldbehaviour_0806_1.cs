using System;
using Aspose.Svg;
using Aspose.Svg.Rendering.Pdf;
using Aspose.Svg.Saving;

class Program
{
    static void Main()
    {
        // 1. Load the SVG that contains form elements.
        var svgDocument = new SVGDocument("input.svg");

        // 2. Create PDF‑specific save options.
        var pdfOptions = new PdfSaveOptions();

        // 3. Choose how form fields should appear in the PDF.
        //    Change to FormFieldBehaviour.Flattened to make them non‑editable.
        pdfOptions.FormFieldBehaviour = FormFieldBehaviour.Interactive;

        // (optional) give the PDF a title – shows how to reach DocumentInfo.
        pdfOptions.DocumentInfo.Title = "Sample SVG → PDF";

        // 4. Render the SVG to a PDF file.
        svgDocument.Save("output.pdf", pdfOptions);
    }
}
