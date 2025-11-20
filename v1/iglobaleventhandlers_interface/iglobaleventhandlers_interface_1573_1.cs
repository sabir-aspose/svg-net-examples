using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load a simple SVG that contains a <rect> element.
        var doc = new SVGDocument("sample.svg");

        // Find the first rectangle – it implements IGlobalEventHandlers.
        var rect = doc.RootElement.GetElementsByTagName("rect")[0] as IGlobalEventHandlers;

        // Attach a click handler.
        rect.OnClick += (sender, args) =>
        {
            Console.WriteLine("Rectangle was clicked!");
        };

        // Attach an error handler (just for demonstration).
        rect.OnError += (sender, args) =>
        {
            Console.WriteLine("An error occurred while processing the rectangle.");
        };

        // Render the SVG (the handlers will be invoked during rendering if the events fire).
        doc.RenderToFile("output.png");
    }
}
