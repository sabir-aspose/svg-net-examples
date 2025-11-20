using System.Drawing;                     // for Color, SolidBrush
using Aspose.Svg;                         // core SVG API
using Aspose.Svg.Rendering.Pdf;           // PdfDevice and PdfGraphicContext

class Program
{
    static void Main()
    {
        // 1. Create a PDF device that writes the result to a file.
        using var pdfDevice = new PdfDevice("output.pdf");

        // 2. Create the graphic‑context that will be used by the device.
        var gfx = new PdfGraphicContext();

        // 3. Set global drawing parameters.
        gfx.FillBrush        = new SolidBrush(Color.CornflowerBlue); // default fill colour
        gfx.CharacterSpacing = 1.5f;                                 // extra spacing between characters
        // gfx.Font = new Font("Arial", FontStyle.Regular);          // (optional) default font

        // 4. Load an SVG document.
        var svgDoc = new SvgDocument("sample.svg");

        // 5. Render the SVG into the PDF using the prepared graphic context.
        //    (PdfDevice exposes a Render method that accepts the document and a
        //     GraphicContext – the exact overload may differ in newer versions.)
        pdfDevice.Render(svgDoc, gfx);
    }
}
