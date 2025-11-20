using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Window;

class Program
{
    static void Main()
    {
        // Load an SVG document (replace with a valid path or stream)
        var svgDoc = new SvgDocument("sample.svg");

        // Get the browsing context associated with the document
        IBrowsingContext context = svgDoc.BrowsingContext;

        // Retrieve the WindowProxy object from the context
        IWindow window = context.Window;

        // Use a documented IWindow member – show a modal alert
        window.Alert("Hello from Aspose.SVG IWindow!");

        // Example of accessing the top‑level window (also documented)
        IWindow topWindow = window.Top;
        Console.WriteLine("Top window reference obtained: " + (topWindow != null));
    }
}
