using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load a simple SVG document
        var doc = new SVGDocument("sample.svg");

        // Get the first <rect> element (any element that implements IGlobalEventHandlers works)
        var rect = (SvgRectElement)doc.RootElement.GetElementsByTagName("rect")[0];

        // Subscribe to the OnMouseUp event
        rect.OnMouseUp += Rect_OnMouseUp;

        // Normally you would display the SVG in a viewer; here we just keep the app alive
        Console.WriteLine("Press ENTER after clicking the rectangle in the viewer...");
        Console.ReadLine();
    }

    // Event handler that matches the DOMEventHandler delegate signature
    private static void Rect_OnMouseUp(object sender, DOMEventArgs e)
    {
        Console.WriteLine("Mouse button released over the rectangle.");
    }
}
