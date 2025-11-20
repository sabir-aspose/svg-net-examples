using System;
using Aspose.Svg;
using Aspose.Svg.Rendering.Pdf;

class Program
{
    static void Main()
    {
        // Load an SVG that contains form fields
        var svgDocument = new SvgDocument("form.svg");

        // Create a PDF device – this is the object that writes the PDF output.
        // The constructor overload that accepts a FormFieldBehaviour enum is
        // documented in the Aspose.SVG reference.
        using (var pdfDevice = new PdfDevice("output.pdf",
                                            FormFieldBehaviour.Interactive)) // or .Flattened
        {
            // Render the SVG into the PDF device
            svgDocument.Render(pdfDevice);
        }

        Console.WriteLine("PDF created with interactive form fields.");
    }
}
