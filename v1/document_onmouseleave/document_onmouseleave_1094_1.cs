using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load an SVG file (replace with a real path or stream)
        Document svgDoc = new Document("sample.svg");

        // Subscribe to the OnMouseLeave event
        svgDoc.OnMouseLeave += SvgDoc_OnMouseLeave;

        // Keep the application alive so you can move the mouse over the SVG.
        // In a real UI you would render the document in a viewer control.
        Console.WriteLine("Move the mouse over the SVG and then leave the area...");
        Console.ReadLine();   // Wait for user input before exiting
    }

    // Event handler that matches the DOMEventHandler delegate signature
    private static void SvgDoc_OnMouseLeave(object sender, DOMEventArgs e)
    {
        Console.WriteLine("Mouse has left the SVG document.");
    }
}
