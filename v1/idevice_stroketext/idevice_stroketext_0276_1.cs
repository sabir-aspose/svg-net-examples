using System.Drawing;                     // PointF
using Aspose.Svg;                         // SvgDocument
using Aspose.Svg.Rendering;               // IDevice

class Program
{
    static void Main()
    {
        // 1. Load (or create) an SVG document.
        var svgDoc = new SvgDocument();

        // 2. Obtain a concrete IDevice implementation.
        //    In a real program you would use a renderer such as SvgRenderer,
        //    PdfRenderer, etc.  Here we just show the required steps.
        IDevice device = GetRenderingDevice(svgDoc);   // <-- replace with your device

        // 3. Stroke a text string at the desired coordinates.
        device.StrokeText("Hello Aspose.SVG", new PointF(30, 80));

        // 4. Save the modified SVG (or export to another format).
        svgDoc.Save("StrokedText.svg");
    }

    // Helper that returns a concrete IDevice – implementation‑specific.
    // For example:  return new SvgRenderer(svgDoc);
    static IDevice GetRenderingDevice(SvgDocument doc)
    {
        // Placeholder – insert the actual renderer you are using.
        throw new NotImplementedException("Replace with a real IDevice instance.");
    }
}
