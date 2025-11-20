using System;
using Aspose.Svg;               // Core namespace
using Aspose.Svg.Dom;           // DOM classes (SVGDocument, SVGViewElement)

class Program
{
    static void Main()
    {
        // 1. Create a new empty SVG document
        var doc = new SVGDocument();

        // 2. Add a <view> element (you could also use the root <svg> element)
        var view = (SVGViewElement)doc.CreateElement("view");
        doc.RootElement.AppendChild(view);

        // 3. Disable zooming and panning for this view
        view.ZoomAndPan = SVGZoomAndPan.SVG_ZOOMANDPAN_DISABLE;

        // 4. Save the SVG – the file will contain zoomAndPan="disable"
        doc.Save("zoomAndPan-disabled.svg");

        Console.WriteLine("SVG created with zoomAndPan=\"disable\".");
    }
}
