using Aspose.Svg;
using Aspose.Svg.Rendering.Pdf;
using Aspose.Svg.Rendering.Pdf.Encryption;

class Program
{
    static void Main()
    {
        // 1. Load an SVG document (any valid SVG file)
        var svgDoc = new SvgDocument("sample.svg");

        // 2. Define the encryption details:
        //    – user password: "user"
        //    – owner password: "owner"
        //    – permissions: allow printing only
        //    – algorithm: 128‑bit RC4
        var encInfo = new PdfEncryptionInfo(
            userPassword: "user",
            ownerPassword: "owner",
            permissions: PdfPermissions.PrintDocument,
            encryptionAlgorithm: PdfEncryptionAlgorithm.RC4_128);

        // 3. Attach the encryption info to rendering options
        var pdfOptions = new PdfRenderingOptions
        {
            Encryption = encInfo
        };

        // 4. Render the SVG to an encrypted PDF
        var renderer = new PdfRenderer();
        renderer.Render(svgDoc, "encrypted_output.pdf", pdfOptions);
    }
}
