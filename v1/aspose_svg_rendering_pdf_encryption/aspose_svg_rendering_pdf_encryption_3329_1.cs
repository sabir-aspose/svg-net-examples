using Aspose.Svg;
using Aspose.Svg.Rendering.Pdf;
using Aspose.Svg.Rendering.Pdf.Encryption;

class Program
{
    static void Main()
    {
        // 1. Load the source SVG
        var svg = new SvgDocument(@"input.svg");

        // 2. Define encryption details
        var encInfo = new PdfEncryptionInfo(
            userPassword: "user123",          // password required to open the PDF
            ownerPassword: "owner456",        // password that gives full rights
            permissions: PdfPermissions.Print, // allow only printing
            encryptionAlgorithm: PdfEncryptionAlgorithm.Aes128 // AES‑128 encryption
        );

        // 3. Set rendering options and plug the encryption info
        var options = new PdfRenderingOptions
        {
            Encryption = encInfo
        };

        // 4. Render the SVG to an encrypted PDF
        svg.Save(@"output.pdf", options);
    }
}
