using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document (empty root <svg> element)
        var svgDoc = new SVGDocument();

        // 2. Build an <image> element and embed a local PNG as a Base‑64 href
        var imageBuilder = new SVGImageElementBuilder(svgDoc)
            .HrefBase64FromFile(@"C:\Images\logo.png")   // <-- the API we are demonstrating
            .AddStyle("width:120px; height:80px;");      // optional styling

        // 3. Append the built element to the document root
        svgDoc.Root.AppendChild(imageBuilder.Build());

        // 4. Save the SVG file – the image data is now embedded inside the file
        svgDoc.Save(@"C:\Output\embedded_image.svg");
        Console.WriteLine("SVG with embedded image created.");
    }
}
