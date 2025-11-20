using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load an SVG document
        var doc = new SVGDocument("sample.svg");

        // Find the first <rect> element (any element that implements IGlobalEventHandlers works)
        var rect = doc.RootElement.GetElementsByTagName("rect")[0] as IGlobalEventHandlers;

        // Subscribe to the OnMouseEnter event
        rect.OnMouseEnter += OnRectMouseEnter;

        // Keep the console alive so you can move the mouse over the SVG in a viewer
        Console.WriteLine("Hover over the rectangle in the SVG viewer...");
        Console.ReadLine();
    }

    // Event handler that matches the DOMEventHandler delegate signature
    private static void OnRectMouseEnter(object sender, DOMEventArgs e)
    {
        Console.WriteLine("Mouse entered the rectangle!");
        // Example of modifying the element (optional)
        var element = sender as SvgElement;
        element?.SetAttribute("fill", "orange");
    }
}
