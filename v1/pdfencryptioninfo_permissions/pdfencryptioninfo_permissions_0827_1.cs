using System;
using Aspose.Svg;
using Aspose.Svg.Rendering.Pdf;
using Aspose.Svg.Rendering.Pdf.Encryption;

class Program
{
    static void Main()
    {
        // 1. Load an SVG document
        var svg = new SVGDocument("input.svg");

        // 2. Create encryption info:
        //    – user password: "user"
        //    – owner password: "owner"
        //    – allowed actions: print the document and extract its content
        //    – encryption algorithm (any supported algorithm, e.g., AES256)
        var encInfo = new PdfEncryptionInfo(
            userPassword: "user",
            ownerPassword: "owner",
            permissions: PdfPermissions.PrintDocument | PdfPermissions.ExtractContent,
            encryptionAlgorithm: PdfEncryptionAlgorithm.AES256);

        // 3. Attach the encryption info to rendering options
        var pdfOptions = new PdfRenderingOptions
        {
            Encryption = encInfo          // <-- this is where Permissions are used
        };

        // 4. Render the SVG to an encrypted PDF
        svg.Save("output.pdf", pdfOptions);
    }
}
