using System;
using System.Collections.Generic;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Mutations;

class Program
{
    static void Main()
    {
        // Load a simple SVG document
        var doc = new SVGDocument();
        var rect = doc.CreateElement("rect");
        rect.SetAttribute("width", "100");
        rect.SetAttribute("height", "50");
        doc.RootElement.AppendChild(rect);

        // Create the observer callback
        MutationCallback callback = (records, observer) =>
        {
            foreach (var rec in records)
                Console.WriteLine($"Mutation type: {rec.Type}");
        };

        // Create the observer
        var observer = new MutationObserver(callback);

        // Configure the options
        var options = new MutationObserverInit
        {
            Attributes = true,
            AttributeOldValue = true,
            AttributeFilter = new List<string> { "width", "height" }
        };

        // ---- Using Values ----
        Console.WriteLine("Configured option values:");
        foreach (object val in options.Values)
        {
            // The collection holds the raw option values (bool, List<string>, etc.)
            Console.WriteLine($"  {val}");
        }

        // Start observing the rectangle element
        observer.Observe(rect, options);

        // Trigger a mutation
        rect.SetAttribute("width", "150");   // will fire the callback
    }
}
