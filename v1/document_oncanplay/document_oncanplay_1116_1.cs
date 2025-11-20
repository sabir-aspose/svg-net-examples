using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Create (or load) an SVG document.
        // Here we just instantiate an empty Document for the demo.
        Document svgDoc = new Document();

        // Subscribe to the OnCanplay event.
        svgDoc.OnCanplay += SvgDoc_OnCanplay;

        // In a real scenario the document would be rendered or played,
        // causing the canplay event to fire.
        // For this minimal example we invoke the handler manually
        // to show the wiring works.
        svgDoc.OnCanplay?.Invoke(svgDoc, EventArgs.Empty);
    }

    // Event handler that matches the DOMEventHandler signature.
    private static void SvgDoc_OnCanplay(object sender, EventArgs e)
    {
        Console.WriteLine("OnCanplay event fired – media is ready to play.");
    }
}
