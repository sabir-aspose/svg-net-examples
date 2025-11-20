using System;
using Aspose.Svg;
using Aspose.Svg.Rendering.Pdf;
using Aspose.Svg.Rendering.Pdf.Encryption;

class Program
{
    static void Main()
    {
        // Load an SVG document
        var svgDoc = new SVGDocument("input.svg");

        // Define encryption details
        var encryptInfo = new PdfEncryptionInfo(
            userPassword: "user123",               // password required to open
            ownerPassword: "owner456",             // full‑access password
            permissions: PdfPermissions.Print,     // allow only printing
            encryptionAlgorithm: PdfEncryptionAlgorithm.RC4_128);

        // Set rendering options and attach the encryption info
        var pdfOptions = new PdfRenderingOptions
        {
            Encryption = encryptInfo               // <‑‑ enable encryption
        };

        // Render the SVG to an encrypted PDF
        svgDoc.Save("output.pdf", pdfOptions);
        Console.WriteLine("Encrypted PDF created.");
    }
}
