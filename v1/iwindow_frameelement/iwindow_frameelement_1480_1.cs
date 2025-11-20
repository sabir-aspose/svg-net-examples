using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Window;

class Program
{
    static void Main()
    {
        // 1. Load an SVG file (any valid SVG will do)
        SvgDocument svgDoc = new SvgDocument("sample.svg");

        // 2. Obtain the window (browsing context) that owns the document
        //    IBrowsingContext is implemented by SvgDocument, so we can cast.
        IWindow window = ((IBrowsingContext)svgDoc).Window;

        // 3. Get the frame element that contains the document (if any)
        Element frameElement = window.FrameElement;

        // 4. Show the result
        if (frameElement != null)
        {
            Console.WriteLine($"Frame element tag: {frameElement.TagName}");
        }
        else
        {
            Console.WriteLine("The SVG document is not embedded in a frame element (FrameElement is null).");
        }

        // Clean‑up
        svgDoc.Dispose();
    }
}
