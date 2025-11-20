using System;
using Aspose.Svg;
using Aspose.Svg.Rendering.Pdf;

class Program
{
    static void Main()
    {
        // 1. Load the source SVG
        var svgDocument = new SvgDocument("input.svg");

        // 2. Prepare PDF rendering options
        var pdfOptions = new PdfRenderingOptions();

        // 3. Set the desired keywords for the output PDF
        pdfOptions.DocumentInfo.Keywords = "Aspose, SVG, PDF, example";

        // (optional) you can also set other metadata, e.g. Title, Author, etc.
        // pdfOptions.DocumentInfo.Title = "Sample PDF";
        // pdfOptions.DocumentInfo.Author = "John Doe";

        // 4. Render the SVG to a PDF file using the options above
        svgDocument.Save("output.pdf", pdfOptions);
    }
}
