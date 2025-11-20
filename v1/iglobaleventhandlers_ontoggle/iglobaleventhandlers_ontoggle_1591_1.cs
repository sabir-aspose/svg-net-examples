using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load a simple SVG document (or create one)
        var svgDoc = new SVGDocument();
        var root   = svgDoc.RootElement;               // <svg> element implements IGlobalEventHandlers

        // Attach a handler to the OnToggle event
        root.OnToggle += (sender, args) =>
        {
            Console.WriteLine("Toggle event fired on element: " + ((ISvgElement)sender).TagName);
        };

        // Simulate a toggle – in a real scenario the event is raised by the renderer
        // Here we invoke the handler manually for demonstration purposes
        root.OnToggle?.Invoke(root, EventArgs.Empty);

        // (Optional) Save the document if you need to inspect it
        // svgDoc.Save("output.svg");
    }
}
