using Aspose.Svg;
using Aspose.Svg.Rendering.Pdf;
using Aspose.Svg.Rendering.Pdf.Encryption;

class Program
{
    static void Main()
    {
        // 1. Load the SVG file
        var svgDoc = new SVGDocument("input.svg");

        // 2. Create encryption details
        //    – user password: "user123"
        //    – owner password: "ownerSecret"  <-- full‑access password
        //    – permissions: allow printing and content modification
        //    – encryption algorithm: choose one from PdfEncryptionAlgorithm enum
        var encryption = new PdfEncryptionInfo(
            userPassword: "user123",
            ownerPassword: "ownerSecret",
            permissions: PdfPermissions.PrintDocument | PdfPermissions.ModifyContent,
            encryptionAlgorithm: PdfEncryptionAlgorithm.AES256);   // any supported algorithm

        // 3. Attach the encryption info to rendering options
        var renderOpts = new PdfRenderingOptions
        {
            Encryption = encryption
        };

        // 4. Save the SVG as an encrypted PDF
        svgDoc.Save("output.pdf", renderOpts);
    }
}
