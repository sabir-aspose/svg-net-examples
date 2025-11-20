using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load an existing SVG file (or create a new Document())
        Document doc = new Document("sample.svg");

        // Subscribe to the OnShow event
        doc.OnShow += (sender, args) =>
        {
            Console.WriteLine("Document OnShow event fired.");
        };

        // Perform an operation that causes the document to be processed.
        // In a real viewer the event would fire automatically when the SVG is displayed.
        // Here we simply save the document – the internal rendering pipeline will raise OnShow.
        doc.Save("output.svg");
    }
}
