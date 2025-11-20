using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // 1. Load an SVG file (or create a new one)
        var svgDoc = new SVGDocument("sample.svg");

        // 2. The root element implements IGlobalEventHandlers
        var root = svgDoc.DocumentElement;   // type: SVGSVGElement

        // 3. Subscribe to the OnLoadStart event
        root.OnLoadStart += OnLoadStartHandler;

        // 4. Trigger the loading process – calling Render forces the document to be parsed
        //    (any rendering target can be used; here we just render to a bitmap)
        using (var bitmap = new Aspose.Svg.Rendering.Image.SvgBitmapRenderer())
        {
            bitmap.Render(svgDoc);
        }
    }

    // Event handler that matches the DOMEventHandler delegate signature
    private static void OnLoadStartHandler(object sender, DOMEventArgs e)
    {
        Console.WriteLine("SVG load has started.");
    }
}
