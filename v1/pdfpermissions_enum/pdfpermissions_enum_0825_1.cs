using System;
using Aspose.Svg;
using Aspose.Svg.Rendering.Pdf;
using Aspose.Svg.Rendering.Pdf.Encryption;

class Program
{
    static void Main()
    {
        // 1. Load an SVG document
        var svg = new SvgDocument("input.svg");

        // 2. Define the permissions you want to allow:
        //    – allow printing
        //    – allow content extraction
        PdfPermissions allowed = PdfPermissions.PrintDocument | PdfPermissions.ExtractContent;

        // 3. Create encryption information (owner & user passwords, permissions, algorithm)
        var encInfo = new PdfEncryptionInfo(
            ownerPassword: "ownerSecret",
            userPassword:  "userSecret",
            permissions:   allowed,
            algorithm:     PdfEncryptionAlgorithm.RC4_128);   // 128‑bit RC4

        // 4. Create a PDF rendering device and attach the encryption info
        using (var pdfDevice = new PdfDevice("output.pdf", svg, encInfo))
        {
            // 5. Render the SVG into the encrypted PDF
            pdfDevice.Render();
        }

        Console.WriteLine("PDF created with selected permissions.");
    }
}
