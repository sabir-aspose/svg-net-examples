using System;
using System.Collections.Generic;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Mutations;

class Program
{
    // Callback that will be called whenever a mutation occurs
    private static void OnMutated(IList<MutationRecord> mutations, MutationObserver observer)
    {
        foreach (var record in mutations)
        {
            Console.WriteLine($"Attribute '{record.AttributeName}' changed. Old value = '{record.OldValue}'.");
        }
    }

    static void Main()
    {
        // Load a simple SVG document
        var doc = new SVGDocument();
        var rect = doc.CreateElement("rect");
        doc.RootElement.AppendChild(rect);

        // 1️⃣ Create the observer with the callback
        var observer = new MutationObserver(OnMutated);

        // 2️⃣ Build the options (MutationObserverInit)
        var init = new MutationObserverInit
        {
            Attributes = true,                     // watch attribute changes
            AttributeOldValue = true,              // keep the previous value
            AttributeFilter = new List<string> { "fill", "stroke" } // only these attributes
        };

        // 3️⃣ Start observing the rectangle (the overload that accepts options exists in the library)
        observer.Observe(rect, init);

        // Trigger a mutation – change an attribute that matches the filter
        rect.SetAttribute("fill", "red");

        // Give the observer a chance to fire (in a real app the event loop would do this)
        observer.Disconnect();   // stop observing when we are done
    }
}
