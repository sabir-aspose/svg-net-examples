using Aspose.Svg;
using Aspose.Svg.Rendering.Pdf;
using Aspose.Svg.Rendering.Pdf.Encryption;

class Program
{
    static void Main()
    {
        // Load the SVG you want to convert
        var svg = new SvgDocument("input.svg");

        // Create rendering options for PDF
        var pdfOptions = new PdfRenderingOptions();

        // Define encryption: user password, owner password, permissions, algorithm
        var encryption = new PdfEncryptionInfo(
            userPassword: "user123",                     // password required to open the PDF
            ownerPassword: "owner456",                   // password that grants full rights
            permissions: PdfPermissions.Print,           // allow only printing
            encryptionAlgorithm: PdfEncryptionAlgorithm.AES_128); // AES‑128 encryption

        // Attach the encryption info to the rendering options
        pdfOptions.Encryption = encryption;

        // Render the SVG to an encrypted PDF file
        using (var pdfDevice = new PdfDevice("output.pdf", pdfOptions))
        {
            svg.RenderTo(pdfDevice);
        }
    }
}
