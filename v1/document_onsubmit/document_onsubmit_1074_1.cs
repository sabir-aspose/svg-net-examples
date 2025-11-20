using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load an SVG document (any SVG that may contain a <form> element)
        Document doc = new Document("sample.svg");

        // Subscribe to the OnSubmit event
        doc.OnSubmit += Doc_OnSubmit;

        // At this point the document is ready – when a submit event occurs
        // (e.g., a user clicks a <button type="submit"> inside the SVG),
        // the handler will be called.
        // For demonstration we simply keep the console alive.
        Console.WriteLine("Document loaded – press Enter to exit.");
        Console.ReadLine();
    }

    // Event handler that matches the DOMEventHandler delegate
    private static void Doc_OnSubmit(object sender, DOMEventArgs e)
    {
        Console.WriteLine("Submit event received!");
        // You can inspect e.Target, prevent default action, etc., if needed.
    }
}
