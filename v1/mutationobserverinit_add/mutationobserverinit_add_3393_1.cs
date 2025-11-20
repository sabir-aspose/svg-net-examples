using System;
using System.Collections.Generic;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Mutations;

class Program
{
    // Callback that will be called when a mutation occurs
    private static void OnMutated(IList<MutationRecord> mutations,
                                  MutationObserver observer)
    {
        foreach (var record in mutations)
        {
            Console.WriteLine($"Mutation type: {record.Type}");
            if (record.AttributeName != null)
                Console.WriteLine($"  attribute changed: {record.AttributeName}");
        }
    }

    static void Main()
    {
        // Load a simple SVG document
        var doc = new SVGDocument();
        var root = doc.RootElement;               // <svg> node

        // Create the observer and give it the callback
        var observer = new MutationObserver(OnMutated);

        // Build the options collection
        var options = new MutationObserverInit();

        // Add the options we need – this is what Add does
        options.Add("attributes", true);           // watch attribute changes
        options.Add("attributeOldValue", true);    // keep the old value
        // options.Add("attributeFilter", new List<string> { "fill", "stroke" });

        // Start observing the <svg> element with the configured options
        observer.Observe(root, options);

        // Trigger a mutation – change an attribute programmatically
        root.SetAttribute("fill", "red");

        // Give the observer a moment to fire (in real code you would keep the app alive)
        System.Threading.Thread.Sleep(100);
        observer.Disconnect();
    }
}
