using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Mutations;

class Program
{
    // Callback that will be called when a mutation occurs
    private static void OnMutated(MutationRecord[] records, MutationObserver observer)
    {
        foreach (var rec in records)
            Console.WriteLine($"Attribute changed: {rec.AttributeName}");
    }

    static void Main()
    {
        // Load a simple SVG document
        var doc = new SVGDocument();
        var rect = doc.CreateElement("rect");
        rect.SetAttribute("width", "100");
        rect.SetAttribute("height", "50");
        doc.RootElement.AppendChild(rect);

        // Create the observer with the callback
        var observer = new MutationObserver(OnMutated);

        // Configure the options – using the Item indexer
        var options = new MutationObserverInit();
        options["attributes"] = true;            // watch attribute changes
        options["attributeOldValue"] = true;    // request old value
        // you could also use the strongly‑typed properties:
        // options.Attributes = true;
        // options.AttributeOldValue = true;

        // Start observing the rectangle node
        observer.Observe(rect, options);

        // Trigger a mutation (change an attribute)
        rect.SetAttribute("fill", "red");

        // Give the observer a chance to fire (in real code you might wait)
        observer.Disconnect(); // stop observing
    }
}
