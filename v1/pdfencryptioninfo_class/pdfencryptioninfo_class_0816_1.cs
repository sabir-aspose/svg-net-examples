using System;
using Aspose.Svg;
using Aspose.Svg.Rendering.Pdf;
using Aspose.Svg.Rendering.Pdf.Encryption;

class Program
{
    static void Main()
    {
        // 1. Load an SVG document
        var svg = new SvgDocument(@"input.svg");

        // 2. Create encryption details
        var encryption = new PdfEncryptionInfo(
            userPassword: "user123",          // password required to open the PDF
            ownerPassword: "owner123",        // password that gives full control
            permissions: PdfPermissions.Print,   // allowed operation (example)
            encryptionAlgorithm: PdfEncryptionAlgorithm.AES256); // algorithm (example)

        // 3. Set up PDF rendering options and attach the encryption info
        var pdfOptions = new PdfRenderingOptions
        {
            Encryption = encryption
        };

        // 4. Render the SVG to an encrypted PDF file
        svg.Save(@"output.pdf", pdfOptions);
    }
}
