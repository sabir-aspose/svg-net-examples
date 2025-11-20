using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document.
        var doc = new SVGDocument();

        // 2. Add a <view> element to the document.
        var view = (SVGViewElement)doc.CreateElementNS(SVGNamespace.SVG, "view");
        doc.RootElement.AppendChild(view);

        // 3. Set the zoomAndPan behaviour.
        //    1 = SVG_ZOOMANDPAN_MAGNIFY (default – zoom & pan allowed)
        //    0 = SVG_ZOOMANDPAN_DISABLE (zoom & pan disabled)
        view.ZoomAndPan = 1;   // enable zoom & pan

        // 4. (Optional) give the view an ID so it can be referenced.
        view.Id = "myView";

        // 5. Save the SVG to a file.
        doc.Save("output.svg");
        Console.WriteLine("SVG with zoomAndPan set saved as output.svg");
    }
}
