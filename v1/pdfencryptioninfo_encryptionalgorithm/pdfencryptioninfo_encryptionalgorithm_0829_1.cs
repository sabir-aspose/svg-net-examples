using System;
using Aspose.Svg;
using Aspose.Svg.Rendering.Pdf;
using Aspose.Svg.Rendering.Pdf.Encryption;

class Program
{
    static void Main()
    {
        // Load an SVG document
        var svgDoc = new SVGDocument("sample.svg");

        // Create encryption details
        var encryptInfo = new PdfEncryptionInfo(
            userPassword: "user123",          // password required to open the PDF
            ownerPassword: "owner123",        // password that gives full rights
            permissions: PdfPermissions.Print, // allow only printing
            encryptionAlgorithm: PdfEncryptionAlgorithm.RC4_128); // 128‑bit RC4

        // Attach the encryption info to rendering options
        var pdfOptions = new PdfRenderingOptions
        {
            Encryption = encryptInfo
        };

        // Render the SVG to an encrypted PDF
        svgDoc.Save("encrypted.pdf", pdfOptions);
    }
}
