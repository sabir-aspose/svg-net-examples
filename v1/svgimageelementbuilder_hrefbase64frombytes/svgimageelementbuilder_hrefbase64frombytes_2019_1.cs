using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Load the image you want to embed (e.g., a PNG file)
        byte[] pngBytes = File.ReadAllBytes("logo.png");   // <-- your image file

        // 2. Create a new SVG document
        var svgDoc = new SVGDocument();

        // 3. Build an <image> element and set its href using the byte array
        var imageBuilder = new SVGImageElementBuilder(svgDoc)
                               .HrefBase64FromBytes(pngBytes, "image/png")
                               .X(10)          // optional: position X
                               .Y(20)          // optional: position Y
                               .Width(200)     // optional: width
                               .Height(100);   // optional: height

        // 4. Append the built element to the root <svg> element
        svgDoc.RootElement.AppendChild(imageBuilder.Build());

        // 5. Save the SVG file – the image is now embedded as a base‑64 data URL
        svgDoc.Save("output.svg");
    }
}
