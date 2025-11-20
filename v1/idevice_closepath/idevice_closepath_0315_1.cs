using System.Drawing;
using Aspose.Svg;
using Aspose.Svg.Rendering;

class Program
{
    static void Main()
    {
        // 1. Load (or create) an SVG document – here we create a tiny one.
        var doc = new SvgDocument();
        doc.Root = new SvgSvgElement(doc);
        var path = new SvgPathElement(doc);
        path.SetAttribute("d", "M10 10 L100 10 L100 100"); // an open triangle
        doc.Root.AppendChild(path);

        // 2. Obtain a rendering device.  In a real scenario you get it from a
        //    rendering pipeline (e.g., SvgRenderer.CreateDevice(...)).
        //    Here we just assume we already have an IDevice instance.
        IDevice device = GetRenderingDevice();   // <-- replace with real code

        // 3. Start a page (size is arbitrary for the demo).
        device.BeginPage(new SizeF(200, 200));

        // 4. Re‑create the same geometry using the low‑level IDevice API.
        device.MoveTo(new PointF(10, 10));
        device.LineTo(new PointF(100, 10));
        device.LineTo(new PointF(100, 100));

        // 5. Close the sub‑path – this adds the missing line back to (10,10).
        device.ClosePath();

        // 6. Fill the closed shape (NonZero is a common fill rule).
        device.Fill(FillRule.NonZero);

        // 7. Finish the page and release resources.
        device.EndPage();
        device.Dispose();

        // (Optional) Save the rendered bitmap – depends on the concrete device.
    }

    // Placeholder – in real code you would create a concrete device, e.g.
    //   var options = new RenderingOptions();
    //   var device = new SvgDevice(options);
    static IDevice GetRenderingDevice()
    {
        throw new NotImplementedException("Create a concrete IDevice instance here.");
    }
}
