using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg;

class Program
{
    static void Main()
    {
        // 1. Create a simple SVG document
        var doc = new SVGDocument();
        var root = doc.RootElement as SVGSVGElement;

        // 2. Add a rectangle that we will attach the event to
        var rect = new SVGRectElement(doc);
        rect.X.BaseVal.Value = 10;
        rect.Y.BaseVal.Value = 10;
        rect.Width.BaseVal.Value = 100;
        rect.Height.BaseVal.Value = 50;
        rect.Fill = new SVGPaint("blue");
        root.AppendChild(rect);

        // 3. Cast to IGlobalEventHandlers and subscribe to an event
        //    (replace OnClick with OnDurationChange when that member is available)
        var handlers = rect as IGlobalEventHandlers;
        if (handlers != null)
        {
            handlers.OnClick += OnRectClicked;   // <-- use OnDurationChange here
        }

        // 4. Save the SVG (optional – just to see the result)
        doc.Save("output.svg");
    }

    // Event handler that matches the DOMEventHandler delegate
    private static void OnRectClicked(object sender, DOMEventArgs e)
    {
        Console.WriteLine("Rectangle was clicked!");
    }
}
