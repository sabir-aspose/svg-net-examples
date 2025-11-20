using System;
using Aspose.Svg;                 // Core Aspose.SVG namespace
using Aspose.Svg.Dom;             // DOM types (IGlobalEventHandlers, DOMEventHandler)

class Program
{
    static void Main()
    {
        // Load an SVG document that contains a <form> element.
        var document = new SVGDocument("sample.svg");

        // The root <svg> element implements IGlobalEventHandlers.
        var root = document.RootElement as IGlobalEventHandlers;
        if (root == null) return;

        // Subscribe to the OnSubmit event.
        root.OnSubmit += OnSvgSubmit;

        // Trigger processing – for the demo we simply render the SVG.
        // During rendering the OnSubmit handler will be called if a form is submitted.
        document.RenderToFile("output.png");
    }

    // Event handler that matches the DOMEventHandler delegate signature.
    private static void OnSvgSubmit(object sender, DOMEventArgs e)
    {
        Console.WriteLine("SVG form submitted. Event source: " + sender);
        // You can inspect e (e.g., e.Type) if needed.
    }
}
