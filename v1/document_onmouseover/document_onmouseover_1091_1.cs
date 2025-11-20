using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load an SVG file into a Document instance
        Document doc = new Document("sample.svg");

        // Subscribe to the OnMouseOver event
        doc.OnMouseOver += Doc_OnMouseOver;

        // (Optional) keep the application alive so you can move the mouse over the rendered SVG.
        // In a real UI you would render the document to a control/window.
        Console.WriteLine("Move the mouse over the SVG – press Enter to exit.");
        Console.ReadLine();
    }

    // Event handler that matches DOMEventHandler delegate
    private static void Doc_OnMouseOver(object sender, Event e)
    {
        // You can inspect the event – here we just write a message.
        Console.WriteLine("Mouse entered the SVG document.");
    }
}
