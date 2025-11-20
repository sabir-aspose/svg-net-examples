using System;
using Aspose.Svg;
using Aspose.Svg.Rendering.Pdf;
using Aspose.Svg.Rendering.Pdf.Encryption;

class Program
{
    static void Main()
    {
        // 1. Load the SVG file
        var svgDocument = new SVGDocument("input.svg");

        // 2. Define the PDF encryption details
        var encryption = new PdfEncryptionInfo(
            userPassword: "user123",          // <-- UserPassword
            ownerPassword: "owner456",        // Owner password (full access)
            permissions: PdfPermissions.Print, // Allowed operation for the user
            encryptionAlgorithm: PdfEncryptionAlgorithm.AES128 // encryption mode
        );

        // 3. Set rendering options and attach the encryption info
        var options = new PdfRenderingOptions
        {
            Encryption = encryption
        };

        // 4. Render the SVG to an encrypted PDF
        using (var pdfStream = System.IO.File.Create("output.pdf"))
        {
            svgDocument.RenderTo(pdfStream, options);
        }

        Console.WriteLine("PDF created with user password protection.");
    }
}
